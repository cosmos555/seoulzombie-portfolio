using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class Monster : Actor,IPointerClickHandler
{
    // 시간 및 물리 관련 상수
    private const int MILLISECONDS_PER_SECOND = 1000;
    private const float BOSS_MASS = 100f; // 보스 물리 질량
    private const float NORMAL_MASS = 1f; // 일반 물리 질량

    // 확률 및 계산 관련 상수
    private const float DROP_RATE_MAX = 100f; // 드롭 확률 최대값
    private const float CAMERA_OFFSET = 100f; // 카메라 오프셋
    private const float STAT_CALCULATION_BASE = 1000f; // 스탯 계산 기준
    private const int LEVEL_THRESHOLD_160 = 160; // 레벨 160 임계값
    private const int LEVEL_THRESHOLD_660 = 660; // 레벨 660 임계값
    private const long HP_MIN_HIGH_LEVEL = 1000000000; // 고레벨 최소 HP
    private const float DEF_RATIO = 100f; // 방어력 비율
    private const int HP_MULTIPLIER = 100; // HP 배수

    // 아이들 이동 관련 상수
    private const float IDLE_MOVE_MIN = 2000f; // 아이들 이동 최소 시간
    private const float IDLE_MOVE_MAX = 5000f; // 아이들 이동 최대 시간
    private const float SHADOW_ALPHA = 0.6f; // 그림자 투명도   

    public string name;
    
    private float moveTick = 0;
    private float deathTime = 0;
    private bool _attack = false;

    private MapManager mapManager;

    private string poolName = "";

    [SerializeField]
    private GameObject body;
    [SerializeField]
    private int level;
    public int Level{
        get{
            return level;
        }
        set{
            level = value;
        }
    }

    public bool InScroll{
        get{
            return inScroll;
        }
        set{
            inScroll = value;
        }
    }

    [SerializeField]
    private bool boss = false;
    public bool Boss{
        get{
            return boss;
        }
        set{
            boss = value;
        }
    }

    private bool forRaid = false;
    public bool ForRaid{
        get{
            return forRaid;
        }
        set{
            forRaid = value;
        }
    }

    private float idleMoveTick = 0f;
    private float idleMoveTime = 0f;
    private float idleMoveTerm = 0f;

    private bool preStat = false;
    public bool PreStat{
        get{
            return preStat;
        }
        set{
            preStat = value;
        }
    }
    

    [SerializeField]
    private bool ore = false;

    [SerializeField]
    private UnityEngine.Rendering.Universal.Light2D light;
    [SerializeField]
    private SpriteRenderer shadow;
    [SerializeField]
    private float lightRate = 0.2f;

    private float scale = 60f;


    // Start is called before the first frame update
    void Start()
    {
        this.SetStat();
        base.Start();
        
        
        scale = transform.localScale.x;

        this.moveTick = Time.time * MILLISECONDS_PER_SECOND;

    
        this.mapManager = Global.controller.MapManager;

        this.body.GetComponent<Animator>().SetTrigger("attack");

        if(GameObject.Find("Global Light")!=null)
            if(this.light!=null) this.light.gameObject.SetActive(false);
        else
            if(this.light!=null) this.light.intensity = lightRate;

        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;
        if(boss) this.physicsBody.mass = BOSS_MASS;
        else this.physicsBody.mass = NORMAL_MASS;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Init(){
        this.moveTick = Time.time * MILLISECONDS_PER_SECOND;
        this.idleMoveTick = this.moveTick;
        this.body.GetComponent<Animator>().SetTrigger("attack");

        this.idleMoveTerm=UnityEngine.Random.Range(IDLE_MOVE_MIN,IDLE_MOVE_MAX);

        this.inScroll = false;
        
        this.preStat = false;
        this.SetStat();
        this.hp = Calc.ResultStat(this.stat,"mhp");//hp최대치로시작
        this.target = null;
        this.dx=0;
        this.dy=0;
        Color bodyColor = this.body.GetComponent<SpriteRenderer>().color;
        bodyColor.a = 1;
        this.body.GetComponent<SpriteRenderer>().color = bodyColor;
        if(this.shadow!=null){
            Color shadowColor = this.shadow.color;
            shadowColor.a = SHADOW_ALPHA;
            this.shadow.color = shadowColor;
        }
        if(this.light!=null){
            this.light.intensity = lightRate;
        }
        this.deathTime=0;
        this.physicsBody.simulated = true;
        if(boss) this.physicsBody.mass = BOSS_MASS;
        else this.physicsBody.mass = NORMAL_MASS;
    }

    // Update is called once per frame
    void Update()
    {
        if(!Global.pause)
        {
            base.Update();

            var now = Time.time * MILLISECONDS_PER_SECOND;

            if(this.target == null){
                if(this.mapManager.Type=="defence")
                    this.target = GameObject.Find("Barricade");
                this.attack = true;
            }

            if(this.hp<=0){
                if(this.deathTime == 0){
                    if(this.deathSound != "") Global.soundManager.Play(this.deathSound);
                    this.body.GetComponent<Animator>().SetTrigger("death");
                    this.deathTime = now;

                    int coinCount = 1;
                    int itemCount = 1;
                    float goldRate = 1f;

                    if(ore){
                        coinCount = 5;
                        itemCount = 0;
                        goldRate = 4f;
                    }
                    else if(boss){
                        coinCount = 20;
                        itemCount = 5;
                        if(Global.data.IsHotTime()) goldRate = 1.5f;
                    }
                    else{
                        if(Global.data.IsHotTime()) goldRate = 1.5f;
                    }
                     

                    //코인 떨구기
                    for(int i = 0 ; i < coinCount ; i++){
                        
                        float rate = UnityEngine.Random.Range(0f,100f);
                        float dropRate = 10f;
                        if(coinCount>1 || rate<=dropRate)
                        {
                            Coin c = Global.poolManager.GetObject("Coin").GetComponent<Coin>();
                            c.transform.position = transform.position;
                            c.delay = i * 0.1f;
                            int price = Mathf.FloorToInt(Calc.MonsterGold(0) * goldRate);
                            c.price = price;
                            c.Init();
                            if(this.mapManager.Type=="mine")
                                this.mapManager.Score += Mathf.RoundToInt(price + price * Global.player.rStat.goldInc);
                        }
                        
                    }
                    
                    //아이템 드랍
                    for(int i = 0 ; i < itemCount ; i++){
                        float rate = UnityEngine.Random.Range(0f,100f);
                        float dropRate = 1f;
                        dropRate += (dropRate * Global.player.rStat.dropInc);    //아이템 드랍률 추가 획득
                        if(boss || rate<=dropRate){
                            DropItem d = Global.poolManager.GetObject("DropItem").GetComponent<DropItem>();
                            d.transform.position = transform.position;
                            Stuff item = Calc.DropItem();
                            d.itemNo = item.value;
                            d.delay = i * 0.1f;
                            d.Init();
                        }
                    }

                   
                    this.physicsBody.simulated = false;

                    Global.data.QuestCheckByNo(0);
                    Global.data.QuestCheckByNo(8);
                    Global.data.Tutorial(1);
                    long exp = Calc.MonsterExp(this.level,boss);//(level*10+100);

                    if(Global.data.IsHotTime()) exp = Mathf.FloorToInt(exp * 1.5f);
                    Global.data.PlayerGetExp(exp,false,false,false); //경험치주기

                    if(Global.data.expTxtOn==1){
                        DamageText expScript = Global.poolManager.GetObject("ExpText").GetComponent<DamageText>();
                        expScript.damage = exp;
                        expScript.transform.position = transform.position;
                        expScript.Init();
                    }
                    

                    this.mapManager.MonsterDie();       //카운팅을 위해 맵 매니저에게 보고
                    this.ClearCondition();
                }
                else{   
                    float rate = (now-this.deathTime)/5000;

                    Color bodyColor = this.body.GetComponent<SpriteRenderer>().color;
                    bodyColor.a = 1 - rate;
                    this.body.GetComponent<SpriteRenderer>().color = bodyColor;
                    if(this.shadow!=null){
                        Color shadowColor = this.shadow.color;
                        shadowColor.a = 0.6f - (rate*0.6f);
                        this.shadow.color = shadowColor;
                    }
                    if(this.light!=null){
                        this.light.intensity = lightRate - (rate*lightRate);
                    }

                    if(now-this.deathTime >= 5000) {
                        if(this.poolName != ""){
                            this.mapManager.MonsterPoolManager.ReturnObject(this.poolName,gameObject);
                        }
                        else{
                            Destroy(gameObject);
                        }
                    }
                }
            }
            else{
                if(!this.stun){
                    if(this._attack){
                        float coolTime = this.attackCooltime /  (1+this.rStat.attSpeedInc);
                        if(now - this.attackTick > coolTime/2){
                            if(this.targetDistance <= this.attackRange)
                            {
                                this.attackTick = 0f;
                                this.ExecuteAttack();
                                this._attack = false;
                            }
                        }
                    }
                }
            }


            //스킬 관련
            for(int i=0;i<this.active.Count;i++)
            {
                if(this.active[i].remainCoolTime>0){
                    float rate = (now - this.active[i].usedTime)/this.active[i].remainCoolTime;
                    if(rate>=1) {
                        rate=1f;
                        this.active[i].remainCoolTime=0;
                        this.active[i].usedTime=0;         
                    }
                }
                else{
                    this.UseActive(i);
                }
                
            }
            

        }


        //맵이 무한일 경우 몬스터 스크롤링
        if(this.inScroll){
            float cameraWidth = 400f;
            if(!Global.controller.SleepMode){
                var screenWidth = Camera.main.orthographicSize * Camera.main.aspect;
                if(screenWidth>cameraWidth) cameraWidth = screenWidth;
            }


            if(this.mapManager.MapMinX==0 || this.mapManager.MapMaxX==0){
                if(this.transform.position.x - Global.player.transform.position.x > cameraWidth+100f){
                    this.transform.position = new Vector3(Global.player.transform.position.x - cameraWidth,this.transform.position.y,this.transform.position.z);
                }
                else if(Global.player.transform.position.x - this.transform.position.x > cameraWidth+100f){
                    this.transform.position = new Vector3(Global.player.transform.position.x + cameraWidth,this.transform.position.y,this.transform.position.z);
                }

                
            }
        }
        else{
            if(Global.controller.MapManager != null){
                float x = 0f;
                Vector3 pos = this.transform.position;
                if(pos.x<Global.controller.MapManager.MapMinX) x=Global.controller.MapManager.MapMinX;
                else if(pos.x>Global.controller.MapManager.MapMaxX) x=Global.controller.MapManager.MapMaxX;
                if(x!=0f){
                    pos.x = x;
                    if(physicsBody!=null)
                        physicsBody.MovePosition(pos);
                    else
                        this.transform.position = pos;
                    
                }
            }
        }

        
    }

    public void SetStat(){
        if(!this.preStat){
            if(level!=0){

                
                float slope = 1000f;
                long min = 0;

                if(level<160) slope = 1000f;
                else if(level<260) slope = 600f;
                else slope = 500f;
                
                if(level>=360) {
                    if(level<510) min = 7000000;
                    else if(level<610) min = 150000000;
                    else if(level<660) min = 1000000000;
                    else if(level<760) min = 3500000000;
                    else min = 20000000000;
                }
        
                
                this.stat.mhp = Convert.ToInt64((Convert.ToInt64(Mathf.Pow(level,level/slope+2) + 10*level) + 10*level*(Convert.ToInt64(level/30f)+1) + 109) * (1+Convert.ToInt64(level/100)/10f))+min;

                long att = Convert.ToInt64(this.stat.mhp/10);
                    this.stat.att = att;
                    this.stat.sat = att;
                this.stat.def =  Mathf.FloorToInt(this.stat.mhp/100f);
                this.stat.msp = 99999999;

                if(level>=610){
                    this.stat.defRate = 0.5f;
                }

                
                if(boss){
                    if(level<360) {
                        this.stat.att *= 3;
                        this.stat.mhp *= 30;
                        this.stat.def *= 3;
                    }
                    else if(level<610){
                        this.stat.att *= 10;
                        this.stat.mhp *= 100;
                        this.stat.def *= 10;
                    }
                    else if(level<700){
                        this.stat.att *= 15;
                        this.stat.mhp *= 100;
                        this.stat.def *= 10;
                    }
                    else{
                        this.stat.att *= 30;
                        this.stat.mhp *= 200;
                        this.stat.def *= 50;
                    }


                }
                else if(ore){
                    this.stat.att = 0;
                    this.stat.moveSpeed = 0;
                }

                if(forRaid){
                    this.stat.att = Global.player.rStat.mhp/6;
                    this.stat.sat = Global.player.rStat.mhp/6;
                    this.stat.mhp = (Global.player.rStat.att+Global.player.rStat.sat)*100;
                    this.stat.def = 0;
                    this.stat.defIgnore = 0.9f;
                    this.stat.defRate = 0.999f;
                }
                
            }
        }
        
    }

    public void OnPointerClick(PointerEventData pointerEventData){

        transform.DOScale(new Vector3(scale*1.1f,scale*1.1f,1f),0f).OnComplete(()=>{
            transform.DOScale(new Vector3(scale,scale,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{

            });

        });


        Player player = GameObject.Find("Player").GetComponent<Player>();
        player.target = this.gameObject;
        player.FixedTarget = true;
    } 

    public Vector3 GetCastingBarPosition(){
        if(this.castingBar!=null){
            return this.castingBar.transform.position;
        }
        else{
            return this.transform.position;
        }
    }
    

    public override void Attack()
    {
        if(this.target != null){
            float now = Time.time * MILLISECONDS_PER_SECOND;
            float coolTime = this.attackCooltime /  (1+this.rStat.attSpeedInc);
            if(now - this.attackTick > coolTime){
                if(this.targetDistance <= this.attackRange)
                {
                    this.body.GetComponent<Animator>().SetTrigger("attack");
                    this.attackTick = now;

                    this.dx = 0;
                    this.dy = 0;

                    this._attack = true;
                    
                }
            }
        }
    }

    public override void damaged(){
        if(this.ore) return;
        if(!this.obj) this.body.GetComponent<Animator>().SetTrigger("damaged");
    }
    public override void MoveInNoTarget(){
        float now = Time.time * 1000;
        if(this.idleMoveTime == 0f)
        {
            if(now - this.idleMoveTick > this.idleMoveTerm){
                this.idleMoveTick = now;
                this.dx = UnityEngine.Random.Range(-1f,1f);
                this.dy = UnityEngine.Random.Range(-1f,1f);
                this.idleMoveTime = UnityEngine.Random.Range(500f,2000f);
            }
        }
        else{
            if(now - this.idleMoveTick > this.idleMoveTime){
                this.idleMoveTime = 0f;
                this.idleMoveTerm = UnityEngine.Random.Range(2000f,5000f);
                this.dx = 0;
                this.dy = 0;
            }
        }
        
    }
    public override void GetDamage(long damage){
        if(this.boss){
            if(this.mapManager != null){
                if(this.mapManager.Type=="raid")
                    this.mapManager.Score += damage;
            }
            
        }
    }
   
    public override void SetStatus(string status, int iValue){
        this.SetStatus(status,true);
    }
    public override void SetStatus(string status, bool value){
        if(this.ore) return;
        if(status == "move") {
            this.body.GetComponent<Animator>().SetBool(status,value);
            this.move = value;
        }
        else if(status == "attack"){
            this.body.GetComponent<Animator>().SetTrigger("attack");
        }
        else if(status == "motionEnd"||status == "motion"||status == "motionStart"){
            this.body.GetComponent<Animator>().SetTrigger("active");
        }
    }
    public override void SetDir(int d){
        if(this.dir != d){
            var bodyScale = this.body.transform.localScale;
            bodyScale.x = Mathf.Abs(bodyScale.x) * d;
            this.body.transform.localScale = bodyScale;
        }
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
    }
}
