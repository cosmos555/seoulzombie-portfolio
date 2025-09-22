using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   //statusText용
using DG.Tweening;

public class Actor : MonoBehaviour
{
    // 시간 관련 상수
    private const int MILLISECONDS_PER_SECOND = 1000;
    private const float RECOVERY_INTERVAL_MS = 5000f; // 회복 간격 (밀리초)

    // 기본값 상수
    private const int DEFAULT_ATTACK_COOLTIME = 1000;
    private const int DEFAULT_ATTACK_RANGE = 300;
    private const long DEFAULT_HP = 100;
    private const int DEFAULT_SP = 100;

    // 거리 및 위치 관련 상수
    private const float MAX_DISTANCE = 999999999f; // 무한대 거리
    private const float GROUND_LIMIT_Y = -100f; // 지면 제한 Y 좌표
    private const float UPPER_LIMIT_Y = 20f; // 상한 Y 좌표
    private const float FOCUS_Z_POSITION = -199f; // 포커스 시 Z 좌표

    // 게임플레이 상수
    private const int RELOAD_SKILL_ID = 100; // 장전 스킬 ID
    private const float SHAKE_DURATION = 0.15f; // 피격 흔들림 지속시간
    private const float POSITION_REDUCE_RATE = 0.1f; // 위치 감소 비율
    private const float FORCED_MOVE_DECAY = 0.9f; // 강제 이동 감쇠율
    private const float DAMAGE_TEXT_INTERVAL = 1f; // 데미지 텍스트 간격
    private const int PI_ROTATION = -180; // 180도 회전
    private const float PI_RADIANS = -3.141592f; // 파이 라디안
    private const float SHAKE_RANGE = 0.05f; // 흔들림 범위
    private const int POSITION_OFFSET_Y = 32; // Y 위치 오프셋
    private const int TARGET_RANDOM_RANGE = 10; // 타겟 랜덤 범위
    private const long MIN_DAMAGE = 1; // 최소 데미지
    private const int EFFECT_POSITION_OFFSET_Y = 28; // 이펙트 Y 위치 오프셋
    private const float MAX_INSTANT_DAMAGE_THRESHOLD = 999f; // 즉사 피해 임계값
    public int attackCooltime = DEFAULT_ATTACK_COOLTIME;
    public int attackRange = DEFAULT_ATTACK_RANGE;
    public long hp = DEFAULT_HP;
    public int sp = DEFAULT_SP;


    public Stat stat;          //기본스탯
    public Stat aStat;          //추가스탯
    public Stat rStat;        //결과스탯
    private long _mhp=0;       //mhp가 달라진 경우를 검사
    private int _msp=0;       //msp가 달라진 경우를 검사

    private int dtCnt = 0;
    private float dtTime = 0f;

    private bool focus = false;
    public bool Focus{
        get{
            return focus;
        }
        set{
            focus = value;
        }
    }

    protected bool inScroll = false;

    [SerializeField]
    protected string deathSound = "";

    [SerializeField]
    private bool immortal = false;
    public bool Immortal{
        get{
            return immortal;
        }
        set{
            immortal = value;
        }
    }

    [SerializeField]
    private Color damagedColor = Color.red;

    [SerializeField]
    private bool isStuck = false;
    public bool IsStuck{
        get{
            return isStuck;
        }
        set{
            isStuck = value;
        }
    }

    //테스트용
    public GameObject statusTest;
    public VariableJoystick joystickTest;

    [SerializeField]
    protected Rigidbody2D physicsBody;

    [SerializeField]
    protected ParticleSystem shellParticle,attackEffect;

    public ParticleSystem AttackEffect{
        get{
            return attackEffect;
        }
    }
    
    private Vector3 imageLocalPosition;

    [SerializeField]
    protected int ammo = 0;
    public int Ammo{
        get{
            return this.ammo;
        }
        set{
            this.ammo = value;
        }
    }
    [SerializeField]
    protected int ammoNow = 0;
    public int AmmoNow{
        get{
            return this.ammoNow;
        }
        set{
            this.ammoNow = value;
        }
    }
    [SerializeField]
    protected int reloadTime = 0;
    public int ReloadTime{
        get{
            return this.reloadTime;
        }
        set{
            this.reloadTime = value;
        }
    }
    [SerializeField]
    protected string reloadSound = "";

    [SerializeField]
    protected string projectile,defaultProjectile;
    
    [SerializeField]
    protected GameObject attackPoint,targetPoint;

    public string Projectile{
        get{
            return this.projectile;
        }
        set{
            this.projectile = value;
        }

    }
    public GameObject AttackPoint{
        get{
            return this.attackPoint;
        }
        set{
            this.attackPoint = value;
        }
    }
    public GameObject TargetPoint{
        get{
            return this.targetPoint;
        }
        set{
            this.targetPoint = value;
        }
    }


    public List<ActiveDC> active;

    [SerializeField]
    protected GameObject image;
    public GameObject Image{
        get{
            return this.image;
        }
    }

    public GameObject target;
    public bool attack = false;
    [HideInInspector] public bool move = false;
    public int dir = 1;

    [HideInInspector] public bool forcedMove = false;

    [SerializeField]
    protected int usingActive = -1;
    public int UsingActive{
        get{
            return usingActive;
        }
        set{
            usingActive = value;
        }
    }
    [SerializeField]
    protected ActiveSpec usingActiveSpec;
    protected float castingStart = 0f;
    [SerializeField]
    protected GameObject _castingBar;
    protected CastingBar castingBar;
    
    public GameObject conditionBar;

    
    [SerializeField]
    protected string hitSound = "Hit";

    
    [SerializeField]
    protected GameObject damagedEffect;


    [SerializeField]
    protected Collider2D visibleCollider;
    public Collider2D VisibleCollider{
        get{
            return this.visibleCollider;
        }
    }


    [SerializeField]
    protected GameObject owner;
    protected Actor ownerActor;
    public GameObject Owner{
        get{
            return owner;
        }
        set{
            owner = value;
        }
    }
    public Actor OwnerActor{
        get{
            return ownerActor;
        }
    }
    
    
    protected Vector2 forcedDir = new Vector2();

    protected float dx = 0;
    protected float dy = 0;

    
    [SerializeField]
    protected Vector2 moveTarget = Vector2.zero;
    public Vector2 MoveTarget{
        get{return moveTarget;}
        set{moveTarget = value;}
    }

    protected float attackTick = 0f;
    
    public int attackTerm = 0;
    public int attackRapid = 1;

    private float recoveryTime = 0f;

    [SerializeField]
    protected string type = "actor";
    public string Type{
        get{
            return this.type;
        }
    }

    protected float targetDistance = MAX_DISTANCE;
    public float TargetDistance{
        get{
            return this.targetDistance;
        }
    }

    private float shake = 0;
    private bool shaken = false;

    [SerializeField]
    protected bool obj = false;
    
    [SerializeField]
    protected bool stun = false;
    public bool Stun{
        get{
            return this.stun;
        }
        set{
            this.stun = value;
        }
    }

    [SerializeField]
    protected bool pet = false;
    public bool Pet{
        get{
            return pet;
        }
    }
    

    // Start is called before the first frame update
    protected void Start()
    {
        this.hp = Calc.ResultStat(this.stat,"mhp");//hp최대치로시작
        this.sp = (int)Calc.ResultStat(this.stat,"msp");//hp최대치로시작

        this.castingBar = _castingBar.GetComponent<CastingBar>();

        this.usingActiveSpec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();

        for(int i=0;i<this.active.Count;i++)
        {
            if(this.active[i].delay !=0f){
                this.active[i].usedTime = Time.time * MILLISECONDS_PER_SECOND;
                this.active[i].remainCoolTime = this.active[i].delay;
            }
        }

        this.imageLocalPosition = this.image.transform.localPosition;

    }
    // Update is called once per frame
    protected void Update()
    {
        var now = Time.time * MILLISECONDS_PER_SECOND;
        
        this.ResultStat();

        if(this.hp<=0){
        }
        else{
            
            if(physicsBody!=null){
                physicsBody.MovePosition(physicsBody.position + forcedDir);
            }
            else{
                Vector3 vel = forcedDir;
                transform.position = transform.position + vel;
            }
            forcedDir *= FORCED_MOVE_DECAY;

            if(!this.stun&&!this.obj){
                //이동하기
                if(this.target != null){
                    this.targetDistance = Vector2.Distance(transform.position,this.target.transform.position);

                    if(this.attack/*&& !this.move*/||this.pet)
                    {
                        
                        if(!this.pet) this.Attack();

                        if(this.targetDistance > this.attackRange){

                            if(!this.forcedMove){ //강제이동이 아닐 경우에만
                                float dX = this.target.transform.position.x - transform.position.x;
                                float dY = this.target.transform.position.y - transform.position.y;
                                Vector3 normal = new Vector3(dX,dY,0);


                                normal = normal.normalized;
                                this.dx = normal.x;
                                this.dy = normal.y;     
                            }
                            
                        }
                        else{
                            
                            if(!this.forcedMove){
                                if(this.attackRange/2f>this.targetDistance){
                                    float dX = this.target.transform.position.x - transform.position.x;
                                    float dY = this.target.transform.position.y - transform.position.y;
                                    Vector3 normal = new Vector3(dX,dY,0);

                                    normal = normal.normalized;
                                    this.dx = -normal.x;    //가로로만..
                                    //세로는 가운데 유지
                                    if(this.transform.position.y<GROUND_LIMIT_Y)
                                        this.dy = Mathf.Abs(normal.y);
                                    else if(this.transform.position.y>UPPER_LIMIT_Y)
                                        this.dy = -Mathf.Abs(normal.y);

                                }//너무 가까우면 멀어지기
                                else{
                                    this.ReduceDPos();
                                }
                            }
                            
                        }
                    }
                    else{
                        this.ReduceDPos();
                    }
                    
                }
                else
                {
                    this.targetDistance = MAX_DISTANCE;
                    if(!this.forcedMove){
                        this.ReduceDPos();
                    }

                    this.MoveInNoTarget();
                }
                
                
                if((this.dx!=0||this.dy!=0)){
                    
                    if(!isStuck){
                        if(this.rStat.moveSpeed!=0) this.SetStatus("move",true);
                        
                        float m = (this.rStat.moveSpeed*(Time.deltaTime));

                        
                        if(physicsBody!=null){

                            Vector2 vel = new Vector2(this.dx,this.dy);
                            physicsBody.MovePosition(physicsBody.position + vel * m);

                            
                        }
                        else{
                            var bodyPosition = transform.position;
                            bodyPosition.x += (this.dx * m);
                            bodyPosition.y += (this.dy * m);
                            transform.position = bodyPosition;
                        }
                        
                    }
                    
                    
                }
                else{
                    
                    this.SetStatus("move",false);
                    
                }

                //타겟 위치에 따른 방향 설정
                int d = 0;
                if(this.target != null){
                    if(this.transform.position.x<this.target.transform.position.x) d = 1;
                    else d = -1;
                }
                else{
                    if(this.dx<0) d = -1;
                    else if(this.dx>0) d = 1;
                }
                

                if(d!=0)
                {
                    //어택 포인트 변경
                    if(this.attackPoint!=null){
                        var apPosition = this.attackPoint.transform.localPosition;
                        apPosition.x = Mathf.Abs(apPosition.x) * d;
                        this.attackPoint.transform.localPosition = apPosition;

                        var apRotation = this.attackPoint.transform.localRotation;
                        if(d>=0) apRotation.y = 0;
                        else apRotation.y = PI_ROTATION;
                        if(this.attackEffect!=null){
                            if(d>=0) this.attackEffect.startRotation = 0;
                            else this.attackEffect.startRotation = PI_RADIANS;
                        }
                        this.attackPoint.transform.localRotation = apRotation;
                    }

                    //타겟 포인트 변경
                    if(this.targetPoint!=null){
                        var apPosition = this.targetPoint.transform.localPosition;
                        apPosition.x = Mathf.Abs(apPosition.x) * d;
                        this.targetPoint.transform.localPosition = apPosition;
                    }
                    
                    this.SetDir(d);
                    this.dir = d;
                }


                //회복 관련 코드
                if(now - recoveryTime > RECOVERY_INTERVAL_MS)
                {
                    if(this.rStat.rhp>0){
                        long heal = this.rStat.rhp;
                        if(Calc.ResultStat(this.rStat,"mhp")-this.hp < heal) heal = Calc.ResultStat(this.rStat,"mhp")-this.hp;
                        if(heal>0){
                            this.hp += heal;
                            this.DmgText(-heal,false,this.transform.localPosition);
                        }
                        
                    }
                    this.sp += this.rStat.rsp;
                    recoveryTime = now;
                }
                
            }else{
                if(!this.obj) this.SetStatus("move",false);
            }
            
            
            //hp최대치 검사
            if(Calc.ResultStat(this.rStat,"mhp") != this._mhp){
                if(this._mhp!=0){
                    float rate = (float)this.hp / (float)this._mhp;
                    this.hp = (long)Mathf.Round((float)Calc.ResultStat(this.rStat,"mhp") * rate);
                }
                this._mhp = Calc.ResultStat(this.rStat,"mhp");
            }
            if(this.hp>Calc.ResultStat(this.rStat,"mhp")) this.hp = Calc.ResultStat(this.rStat,"mhp");
            //sp최대치 검사
            if(Calc.ResultStat(this.rStat,"msp") != this._msp){
                if(this._msp!=0){
                    float rate = (float)this.sp / (float)this._msp;
                    this.sp = Mathf.RoundToInt((float)Calc.ResultStat(this.rStat,"msp") * rate);
                }
                this._msp = (int)Calc.ResultStat(this.rStat,"msp");
            }
            if(this.sp>Calc.ResultStat(this.rStat,"msp")) this.sp = (int)Calc.ResultStat(this.rStat,"msp");
            if(this.usingActive != -1){
                //캐스팅 게이지
                if(_castingBar.activeSelf==false) _castingBar.SetActive(true);
                if(this.usingActiveSpec.usingTime!=0) this.castingBar.prog =  (now - this.castingStart)/this.usingActiveSpec.usingTime;
                if(this.castingStart + this.usingActiveSpec.usingTime <= now){
                    if(!DB_Active.Entity(this.usingActive).atStart){
                        this.ExecuteActive();
                    }
                    //스킬용 장비 반납
                    if(this.type=="player"){
                        
                        this.RefEquipAnim();
                    }
                    this.usingActive = -1;  //사용중끄기
                    if(_castingBar.activeSelf==true) _castingBar.SetActive(false);
                }

                //     // if(now - this.activeAnimationTime >= (term*attackRapid)){
                //     //     this.SetStatus("active",DB_Active.Entity(this.usingActive).animationNo);
                //     //     this.activeAnimationTime = now;
                //     // }
                
                
            }


            //장전관련코드
            if(this.ammo != 0 && this.ammoNow<=0){
                if(this.usingActive==-1){
                    this.usingActive=RELOAD_SKILL_ID;   //장전스킬(특수스킬)
                    if(this.reloadSound!="")
                        Global.soundManager.Play(this.reloadSound);
                    this.usingActiveSpec = ScriptableObject.CreateInstance<ActiveSpec> ();
                    this.usingActiveSpec.usingTime = this.reloadTime;
                    this.castingStart = Time.time*MILLISECONDS_PER_SECOND;
                    this.SetStatus("motionStart",RELOAD_SKILL_ID);
                }
                
            }
        }

        //이동제한 y 70 ~ 200
        float y = 0f;
        Vector3 pos = this.transform.position;
        if(pos.y<Calc.mapMinY) y=Calc.mapMinY+1;
        else if(pos.y>Calc.mapMaxY) y=Calc.mapMaxY-1;
        if(y!=0f){
            pos.y = y;
            this.transform.position = pos;
        }

        if(this.image!=null){   //z좌표 조정 (레이어 앞뒤)
            var imagePosition = this.image.transform.position;
            if(focus) imagePosition.z = FOCUS_Z_POSITION;
            else imagePosition.z = imagePosition.y;
            this.image.transform.position = imagePosition;
        }

        if(this.shake>0f){
            this.shake -= Time.deltaTime;
            this.image.transform.localPosition = this.imageLocalPosition+new Vector3(UnityEngine.Random.Range(-SHAKE_RANGE,SHAKE_RANGE),UnityEngine.Random.Range(-SHAKE_RANGE,SHAKE_RANGE),0f);


            SpriteRenderer[] renderers = this.image.GetComponentsInChildren<SpriteRenderer>();
            for(int i = 0; i < renderers.Length; i++) {
                renderers[i].color = damagedColor;
            }

            this.shaken = true;
        }
        else if(this.shake<=0f){
            if(this.shaken){
                this.image.transform.localPosition = this.imageLocalPosition;
                SpriteRenderer[] renderers = this.image.GetComponentsInChildren<SpriteRenderer>();
                for(int i = 0; i < renderers.Length; i++) {
                    renderers[i].color = Color.white;
                }
                this.shaken = false;
            }
        }


    }

    protected void ReduceDPos(){
        float reduce = POSITION_REDUCE_RATE;
        if(this.dx>0f) 
        {
            if(this.dx-reduce<0f) this.dx = 0f;
            else this.dx -= reduce;
        }
        if(this.dx<0f) 
        {
            if(this.dx+reduce>0f) this.dx = 0f;
            else this.dx += reduce;
        }
        if(this.dy>0f) 
        {
            if(this.dy-reduce<0f) this.dy = 0f;
            else this.dy -= reduce;
        }
        if(this.dy<0f) 
        {
            if(this.dy+reduce>0f) this.dy = 0f;
            else this.dy += reduce;
        }
    }
    
    public void Push(Vector2 dir, float force){
        this.forcedDir = dir.normalized;
        this.forcedDir *= force;
    }

    protected bool PossibleAttack(){
        bool possibleAttack = false;
        if(this.usingActive == -1){
            possibleAttack = true;
        }
        else{
            if(DB_Active.Entity(this.usingActive).possibleAttack){
                possibleAttack = true;
            }
        }
        return possibleAttack;
    }

    public void DmgText(long damage,bool critical){
        this.DmgText(damage,critical,this.transform.localPosition);
    }
    public void DmgText(long damage,bool critical, Vector3 pos){
        float now = Time.time;
        if(now - this.dtTime > DAMAGE_TEXT_INTERVAL){
            this.dtCnt = 0;
            this.dtTime = now;
        }
        else{
            this.dtCnt++;
        }

        if(Global.data.dmgTxtOn==1){
            DamageText dmgScript = Global.poolManager.GetObject("DamageText").GetComponent<DamageText>();
            dmgScript.damage = damage;
            if(critical) dmgScript.Critical = true;
            else dmgScript.Critical = false;
            if(type=="player") dmgScript.Player = true;
            else dmgScript.Player = false;
            dmgScript.transform.position = pos;
            dmgScript.Number = this.dtCnt;
            dmgScript.Init();
        }
        
    }
    public virtual Deal MakeDeal(){
        return this.MakeDeal(false);
    }
    public virtual Deal MakeDeal(bool isSkill){
        Deal deal = new Deal();
        deal.att = Calc.ResultStat(this.rStat,"att");
        if(isSkill) deal.sat = Calc.ResultStat(this.rStat,"sat");
        deal.cat = Calc.ResultStat(this.rStat,"cat");
        deal.criticalRate = this.rStat.criticalRate;
        deal.defIgnore = this.rStat.defIgnore;

        return deal;
    }
    public virtual void PlayBulletShell(){
        this.PlayBulletShell(false);
    }
    public virtual void PlayBulletShell(bool forced){
        if(this.shellParticle!=null) this.shellParticle.Play();
        if(this.attackEffect!=null) this.attackEffect.Play();
    }

    protected void ExecuteAttack(){
        this.ExecuteAttack(true);
    }
    protected void ExecuteAttack(bool sound){

        var b = Global.poolManager.GetObject(projectile);

        this.PlayBulletShell();


        if(this.attackPoint!=null) b.transform.position = this.attackPoint.transform.position;
        else {
            b.transform.position = this.transform.position;
            b.transform.Translate(0,POSITION_OFFSET_Y,0);
        }
        Projectile call = b.GetComponent<Projectile>();


        //주인 정하기
        if(this.ownerActor != null)
            call.Owner = this.ownerActor;
        else
            call.Owner = this;
        //소리관련
            

        call.deal = this.MakeDeal();
        call.range = this.attackRange+10;
        if(this.target != null){
            Actor targetActor = this.target.GetComponent<Actor>();

            if(targetActor != null){
                if(targetActor.targetPoint!=null){
                    call.TargetPos = targetActor.targetPoint.transform.position;
                    call.TargetPos += new Vector3(0f,UnityEngine.Random.Range(-TARGET_RANDOM_RANGE,TARGET_RANDOM_RANGE),0f);
                }
                else{
                    call.TargetPos = this.target.transform.position;
                    call.TargetPos += new Vector3(0,POSITION_OFFSET_Y,0);
                }
            }
            else
            {
                call.TargetPos = this.target.transform.position;
                call.TargetPos += new Vector3(0,POSITION_OFFSET_Y,0);
            }
            
            
        }
        else
        {
            Vector3 tpos = b.transform.position;
            tpos.x += this.dir;
            call.TargetPos = tpos;
        }
        call.dir = this.dir;

        
        call.Init();
    }
    public void ReloadComplete(){
        this.ammoNow = this.ammo + this.rStat.moreAmmo;
    }
    protected void ExecuteActive(){

        if(this.usingActive==RELOAD_SKILL_ID) {
            this.ReloadComplete();
        }
        else{

            var activeInfo = DB_Active.Entity(this.usingActive);

            if(activeInfo.isTarget&&this.target==null){


            }
            else{
                if(activeInfo.motionEnd != 0) {
                    this.SetStatus("motionEnd",activeInfo.motionEnd);
                }

                if(_castingBar.activeSelf==true) _castingBar.SetActive(false);
                
                var obj = activeInfo.activeObject;
                var s = Instantiate(obj, this.transform.position, Quaternion.identity);

                s.transform.localScale = new Vector3(60, 60, 60);
                if(DB_Active.Entity(this.usingActive).sticky)
                {
                    s.transform.parent = transform;
                    s.transform.localPosition = new Vector3(0,0,-this.transform.position.y-5f);
                }
                else
                {
                    Vector3 pos = transform.localPosition;
                    pos.z -= this.transform.position.y+5f;
                    s.transform.localPosition = pos;
                }
                
                s.GetComponent<Active>().OwnerActor = this;
                
                s.GetComponent<Active>().ActiveSpec = this.usingActiveSpec;
                s.GetComponent<Active>().activeNo = this.usingActive;

                
            }

        }
        
    }

    public void FullRecovery(){
        this.hp = Calc.ResultStat(this.rStat,"mhp");
        this.sp = (int)Calc.ResultStat(this.rStat,"msp");
    }

    public void ClearActive(){
        for(int i=0;i<this.active.Count;i++)
        {
            this.active[i].remainCoolTime = 0;
            this.active[i].usedTime = 0;
        }
        this.castingStart = 0;//사용중인스킬종료
        foreach(Transform transform in transform) {
            if(transform.CompareTag("Active")) {
                transform.gameObject.GetComponent<Active>().end();
            }
        }
    }

    public void ClearCondition(){
        foreach(Transform transform in transform) {
            if(transform.CompareTag("Condition")) {
                transform.gameObject.GetComponent<Condition>().end();
            }
        }
    }

    public virtual ErrMsg UseActive(int activeNo){
        ErrMsg errMsg = null;
        if(this.hp>0){
            if(this.usingActive == -1)
            {
                if(this.active[activeNo] != null){
                    if(this.active[activeNo].remainCoolTime==0){

                        this.active[activeNo].usedTime = Time.time * MILLISECONDS_PER_SECOND;
                        this.active[activeNo].remainCoolTime = MILLISECONDS_PER_SECOND;

                        var activeInfo = DB_Active.Entity(this.active[activeNo].no);
                        bool confirm = true;

                        if(activeInfo.isTarget && this.target==null){
                            confirm=false;
                            errMsg = new ErrMsg();
                            errMsg.msg = "need_target";
                        }                        

                        if(confirm){
                            var upgrade = this.active[activeNo].upgrade;
                            
                            Global.soundManager.Play(activeInfo.sound);

                            this.usingActiveSpec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();
                            ActiveSpec lActiveSpec = ScriptableObject.CreateInstance<ActiveSpec> ();//activeInfo.lValue as ActiveSpec;
                            lActiveSpec = Calc.Mul(activeInfo.lValue as ActiveSpec,(float)upgrade) as ActiveSpec;
                            
                            this.usingActiveSpec = Calc.Sum(activeInfo.value as ActiveSpec,lActiveSpec) as ActiveSpec;
                            
                            this.usingActiveSpec = Calc.Min(this.usingActiveSpec,activeInfo.mValue as ActiveSpec) as ActiveSpec;
                            if(activeInfo.isTarget)
                            {
                                if(this.targetDistance<this.usingActiveSpec.minRange && this.usingActiveSpec.minRange!=0f){
                                    errMsg = new ErrMsg();
                                    errMsg.msg = "too_close";
                                    return errMsg;
                                }
                                else if(this.targetDistance>this.usingActiveSpec.maxRange && this.usingActiveSpec.maxRange!=0f){
                                    errMsg = new ErrMsg();
                                    errMsg.msg = "too_far";
                                    return errMsg;
                                }
                            }
                            if(this.sp<this.usingActiveSpec.sp){
                                errMsg = new ErrMsg();
                                errMsg.msg = "not_enough_sp";
                                errMsg.value = (int)this.usingActiveSpec.sp;
                                return errMsg;
                            }
                            this.sp -= Mathf.FloorToInt(this.usingActiveSpec.sp);


                            this.usingActive = this.active[activeNo].no;

                            this.castingStart = Time.time*MILLISECONDS_PER_SECOND;


                            //     //this.SetStatus("active",activeInfo.animationNo,true);

                        
                            //범위 표기가 있으면
                            if(activeInfo.rangeVisual != null){
                                GameObject rangeVisual = activeInfo.rangeVisual;
                                var s = Instantiate(rangeVisual, Vector3.zero, Quaternion.identity);

                                
                                s.transform.parent = transform;
                                s.transform.localPosition = new Vector3(0,0,-1);
                                
                                s.GetComponent<RangeVisual>().UsingTime = this.usingActiveSpec.usingTime;
                                s.GetComponent<RangeVisual>().Owner = gameObject.GetComponent<Actor>();
                            }

                            this.active[activeNo].remainCoolTime = this.usingActiveSpec.coolTime + UnityEngine.Random.Range(0f,this.usingActiveSpec.coolTimeRange);


                            if(activeInfo.atStart){
                                this.ExecuteActive();
                            }
                        }
                    }
                    
                }
            }
        }
        return errMsg;
    }
    public virtual void damaged(){}


    public void hit(Deal deal){
        this.hit(deal,this.transform.localPosition);
    }
    public void hit(Deal deal, Vector3 pos){
        if(this.hp>0){
            long damage = deal.att + deal.sat;

            if(deal.hp!=0f) damage += (long)(this.hp*deal.hp);
            if(deal.mhp!=0f) {
                damage += (long)(Calc.ResultStat(this.rStat,"mhp")*deal.mhp);
            }
            if(deal.lhp!=0f) damage += (long)((Calc.ResultStat(this.rStat,"mhp") - this.hp)*deal.lhp);

            
            //디버깅

            //크리티컬?
            bool critical = false;
            float rate = UnityEngine.Random.Range(0f,1f);
            if(deal.criticalRate>rate) {
                damage += deal.cat;
                critical = true;
            }

            if(damage>0) {
                if(deal.mhp<MAX_INSTANT_DAMAGE_THRESHOLD) //즉사피해인 경우에는 방어력 계산 없음.
                {
                    long def = Calc.ResultStat(this.rStat,"def");
                    //방어율 계산
                    def = (long)(def * (1f - deal.defIgnore));

                    damage -= def;

                    //방어율 계산
                    damage = (long)(damage * (1f - this.rStat.defRate));

                    
                    if(damage>0){
                        this.damaged();
                        this.shake = SHAKE_DURATION;
                    }
                    else if(damage<=0){
                        this.damaged();
                        damage=MIN_DAMAGE;
                    }

                    
                }
                else damage = Calc.ResultStat(this.rStat,"mhp");
            }
            else{
                //회복인 경우
            }

            if(this.obj) damage = MIN_DAMAGE;//그냥 개체는 1뎀만

            this.hp -= damage;

            if(this.immortal) {
                if(this.hp<MIN_DAMAGE) this.hp = MIN_DAMAGE;
            }
            GetDamage(damage);

            if(deal.mhp<MAX_INSTANT_DAMAGE_THRESHOLD){ //즉사피해인 경우에는 데미지 텍스트 없음.
                //0이 아닐 경우에만
                if(damage!=0) this.DmgText(damage,critical,pos);
            }
            

            if(pos!=Vector3.zero){
                if(damagedEffect!=null){
                    GameObject dmgEft = Instantiate(damagedEffect,new Vector3(pos.x,pos.y+EFFECT_POSITION_OFFSET_Y,pos.z), Quaternion.identity);
                }
                
            }
            
            if(damage>0)
            Global.soundManager.Play(hitSound);
        }
    }

    public virtual void SetEquipAnimation(string status,float value){}
    public virtual void SetEquipAnimation(string status,bool value){}
    public virtual void SetEquipAnimation(string status){}
    public virtual void SetEquipAnimation(string status, string type,bool bValue,float fValue){}

    public virtual void SetStatus(string status, bool value){}
    public virtual void SetStatus(string status, float value){}
    public virtual void SetStatus(string status, int iValue){}
    public virtual void SetStatus(string status, int iValue, bool value){}
    public virtual void SetStatus(string status, bool value,float fValue, int iValue){}
    public virtual void SetDir(int d){}
    public virtual void Attack(){}

    public virtual void MoveInNoTarget(){}

    public virtual void GetDamage(long damage){}

    public virtual void RefEquip(){}
    public virtual void RefEquipAnim(){}

    public virtual Stat ResultStat(){ 
        this.rStat = Calc.SumStat(this.stat ,this.aStat);
        return this.rStat; 
    }

    public void SetDpos(float x, float y){
        this.dx = x;
        this.dy = y;
    }
}
