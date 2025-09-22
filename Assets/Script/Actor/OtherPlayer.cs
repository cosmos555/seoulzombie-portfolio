using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   //statusText용
using DG.Tweening;
using TMPro;

public class OtherPlayer : Actor
{
    public int attackCount = 1;
    public int attackType = 1;
    public int defaultRange = 50;

    public bool player = false;
    private bool death = false;

    public int Gender{
        get{
            return this.equip.gender;
        }
        set{
            this.equip.gender = value;
            this.equipSkin.gender = value;
            this.RefEquip();
        }
    }
    
    [SerializeField]
    private GameObject[] maleBody, femaleBody;

    private int _attackRapid = 0;


    private float animSpeed = 600f;

    private float motionStartTime = 0f;
    private float motionTime = 0f;
    private float motionEndTime = 0f;
    public float MotionTime{
        get{return motionTime;}
        set{motionTime = value;}
    }

    [SerializeField]
    private TextMeshPro nameText;
    public TextMeshPro NameText{
        get{return nameText;}
        set{nameText = value;}
    }


    public string Name{
        set{nameText.text = value;}
    }


    private bool inHome = false;
    public bool InHome{
        get{return inHome;}
        set{inHome = value;}
    }
    private float goRoundTerm = 0f;
    private float goRoundTime = 0f;
    

    private bool _active = false;
    private bool _attack = false;
    
    [SerializeField]
    private GameObject light;

    [SerializeField]
    private Animator upperBody,lowerBody,arm,head;

    [SerializeField]
    private CircleCollider2D collision;

    public Weapon weapon;
    public Weapon defaultWeapon;

    public GameObject[] equipAnim;
    public Equip equip;
    public Equip equipSkin;

    private Equip equipActive;

    private bool shotTarget = false;
    private float shotTargetTime = 0f;

    private bool fixedTarget = false;
    public bool FixedTarget{
        get{return fixedTarget;}
        set{fixedTarget = value;}
    }

    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        this.goRoundTerm = UnityEngine.Random.Range(1000f,10000f);
        this.goRoundTime = Time.time * 1000;

        this.type = "otherplayer";
        //아더플레이어는 장전된 상태로 시작
        this.ammoNow = this.ammo + this.rStat.moreAmmo;
    }
    // Update is called once per frame
    void Update()
    {
        if(!Global.pause)
        {
            var now = Time.time * 1000;
            //더미의 움직임
            if(now - this.goRoundTime > this.goRoundTerm){
                this.goRoundTime = now;
                this.goRoundTerm = UnityEngine.Random.Range(5000f,15000f);
                Vector2 pos = this.transform.position;
            }
                
                    
            //         //this.transform.position = pos;
            base.Update();
            if(this.hp<=0){
                if(!death){
                    this.SetStatus("death",true);
                    death=true;

                    this.ClearCondition();
                }
            }
            else{           //살아있을때 시작
                float term = this.attackTerm / (1+this.rStat.attSpeedInc);
                float coolTime = this.attackCooltime /  (1+this.rStat.attSpeedInc);
                
                float animWait = coolTime*0.4f;//200f/(1+this.rStat.attSpeedInc);

                if(this._attack && !this.stun){

                    if(this._attackRapid != 0) animWait = 0f;

                    if(((this._attackRapid>=this.attackRapid) && (now - this.attackTick > term)) || !this.PossibleAttack()){
                        this._attackRapid = 0;
                        this.SetStatus("attack",false);
                    }
                    else{
                        if(now - this.attackTick > term+animWait){

                            
                            for(var i=0;i<this.attackCount;i++){
                                

                                if((this.ammo!=0 && this.ammoNow>0)||this.ammo==0)
                                {
                                    //소리관련
                                    if(i<=0) //처음에만
                                    {
                                        
                                        this.ExecuteAttack();

                                    }
                                    else{
                                        this.ExecuteAttack(false);
                                    }
                        
                                    if(this.ammoNow>0) this.ammoNow--;
                                }
                                else{
                                }
                                
                                    
                            }
                            

                            this._attackRapid++;
                            this.attackTick = now;
                        }
                        
                    }
                    
                }
                else{
                    if(this.attack && !this.stun){
                        if(now - this.attackTick > coolTime){
                            
                            
                            if(this.PossibleAttack()){
                                if(this.target!=null){
                                    if(this.attackRange >= this.targetDistance){
                                        if((this.ammo!=0 && this.ammoNow>0)||this.ammo==0)
                                            this.SetStatus("attack",true);
                                        
                                    }
                                }
                                //else
                            }
                            
                            
                        }
                    }
                }


                //모션 중지시키기
                if(this.motionStartTime < now && this.motionStartTime!=0f){
                    this.SetStatus("motionStart",0);
                    this.motionStartTime = 0f;
                }
                if(this.motionTime < now && this.motionTime!=0f){
                    this.SetStatus("motion",0);
                    this.motionTime = 0f;
                }
                if(this.motionEndTime < now && this.motionEndTime!=0f){
                    this.SetStatus("motionEnd",0);
                    this.motionEndTime = 0f;
                }
            }           //살아있을때 끝


            if(this.target!=null){
                
                
                //슈팅 포지션 잡기
                if(this.attackType>=3)//총일 경우
                {
                    if(!this.shotTarget) this.SetShotTarget(true);
                    this.shotTarget = true;
                    this.shotTargetTime = now;
                }
                else{
                    if(this.shotTarget) this.SetShotTarget(false);
                    this.shotTarget = false;
                }

                if(this.target.GetComponent<Monster>().hp>0){
                    Vector3 pdir = this.target.transform.position - transform.position;
                    if(pdir.x>0) this.dir = 1;
                    else this.dir = -1;
                }
                else{
                    this.target=null;
                    this.fixedTarget = false;//타겟이 죽었을 경우 다시 찾아야 하니
                }

                if(this.targetDistance>1000)
                    this.fixedTarget = false;//타겟이 멀리 있을 경우 다시 찾아야 하니
                
            }
            else
            {
                
                if(now - this.shotTargetTime > 1000){
                    if(this.shotTarget) this.SetShotTarget(false);
                    this.shotTarget = false;
                }
                

                this.fixedTarget = false;//타겟이 없으니까
            }


            //맵 끝에서 흘린 눈물..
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

    public override void PlayBulletShell(bool forced){
        
        if(this.attackType >=3 || forced){
            if(this.shellParticle!=null) this.shellParticle.Play();
            if(this.attackEffect!=null) this.attackEffect.Play();
        }
    }

 
    public override void damaged(){
        if(!this.obj) this.SetStatus("damaged",true);
    }

    public void SetShotTarget(bool shotTarget){
        this.upperBody.SetBool("shotTarget",shotTarget);
        this.lowerBody.SetBool("shotTarget",shotTarget);
        this.arm.SetBool("shotTarget",shotTarget);
        this.head.SetBool("shotTarget",shotTarget);
        foreach(GameObject gameObejct in this.equipAnim){
            gameObejct.GetComponent<Animator>().SetBool("shotTarget",shotTarget);
        }
    }

    
    public void Jump(){
        if(this.collision.enabled){
            this.SetStatus("jump",true);
            this.collision.enabled = false;
            Vector3 vec = this.transform.position;
            vec.z = -200f;
            this.transform.position = vec;
            image.transform.DOLocalMove(new Vector3(0f,1.0f,0f),0.5f).SetEase(Ease.OutQuint).OnComplete(()=>{
                image.transform.DOLocalMove(new Vector3(0f,0f,0f),0.5f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    Vector3 vec = this.transform.position;
                    vec.z = 0f;
                    this.transform.position = vec;
                    this.collision.enabled = true;
                });
            });
        }
        
    }

    public override void SetDir(int d){
        var bodyScale = this.upperBody.transform.localScale;
        bodyScale.x = Mathf.Abs(bodyScale.x) * d;
        this.upperBody.transform.localScale = bodyScale;
        this.lowerBody.transform.localScale = bodyScale;
        this.arm.transform.localScale = bodyScale;
        this.head.transform.localScale = bodyScale;
        foreach(GameObject gameObejct in this.equipAnim){
            gameObejct.transform.localScale = bodyScale;
        }
        
        this.light.transform.localRotation = Quaternion.Euler(new Vector3(0f,0f,-90f * d));
    }

    public void Revival(){
        this.hp = Calc.ResultStat(this.rStat,"mhp");
        this.death = false;
        this.SetStatus("death",false);
        this.SetStatus("ref",true);
    }

    public override void RefEquip(){
        

        if(this.equip.gender==0){
            foreach(var b in this.maleBody) b.SetActive(true);
            foreach(var b in this.femaleBody) b.SetActive(false);
            this.upperBody = this.maleBody[0].GetComponent<Animator>();
            this.lowerBody = this.maleBody[1].GetComponent<Animator>();
            this.head = this.maleBody[2].GetComponent<Animator>();
            this.arm = this.maleBody[3].GetComponent<Animator>();
        }
        else if(this.equip.gender==1){
            foreach(var b in this.maleBody) b.SetActive(false);
            foreach(var b in this.femaleBody) b.SetActive(true);
            this.upperBody = this.femaleBody[0].GetComponent<Animator>();
            this.lowerBody = this.femaleBody[1].GetComponent<Animator>();
            this.head = this.femaleBody[2].GetComponent<Animator>();
            this.arm = this.femaleBody[3].GetComponent<Animator>();
        }
        

        int i=0;
        for(i=0;i<this.equip.Count;i++)
            this.SetEquip(this.equip[i],false,false);

        
        for(i=0;i<this.equipSkin.Count;i++)
            this.SetEquipSkin(this.equipSkin[i],false,false);

        
        this.SetStatus("ref",true);
        this.SetShotTarget(this.shotTarget);
        
    }
    public override void RefEquipAnim(){
        
        int i=0;
        for(i=0;i<this.equip.Count;i++){ //아이템착용
            int itemNo = this.equip[i];
            
            if(itemNo!=-1){
                var item = DB_Item.Entity(itemNo);
                Sticker sticker = Global.data.stickerData.stickerRow[item.sticker].sticker[this.equip.gender];
                for(int x=0;x<sticker.stickType.Length;x++){
                    GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                    part.GetComponent<Animator>().runtimeAnimatorController = sticker.img[x];
                }
            }
            
        }

       for(i=0;i<this.equipSkin.Count;i++){ //아이템착용
            int itemNo = this.equipSkin[i];
            
            if(itemNo!=-1){
                var item = DB_Skin.Entity(itemNo);
                Sticker sticker = Global.data.stickerData.stickerRow[item.sticker].sticker[this.equipSkin.gender];
                for(int x=0;x<sticker.stickType.Length;x++){
                    GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                    part.GetComponent<Animator>().runtimeAnimatorController = sticker.img[x];
                }
            }
        }

        this.SetStatus("ref",true);
        this.SetShotTarget(this.shotTarget);
    }

    public void SetEquipSkin(Equip equipSkin){
        this.equipSkin = equipSkin;
    }
    public void SetEquipSkin(int value, bool unequip, bool sound=true){
        if(value>=0&&value<DB_Skin.CountEntities){
            var skin = DB_Skin.Entity(value);
            if(skin.open){
                if(unequip) {
                    var se = this.equipSkin.GetType().GetField(skin.type);
                    se.SetValue(this.equipSkin,-1);

                    Sticker sticker = Global.data.stickerData.stickerRow[skin.sticker].sticker[this.equipSkin.gender];
                    for(int x=0;x<sticker.stickType.Length;x++){
                        GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                        part.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Assets/Resources/equip_empty");
                    }

                    
                } else {
                    var e = this.equipSkin.GetType().GetField(skin.type);
                    e.SetValue(this.equipSkin,value);

                    Sticker sticker = Global.data.stickerData.stickerRow[skin.sticker].sticker[this.equipSkin.gender];
                    for(int x=0;x<sticker.stickType.Length;x++){
                        GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                        part.GetComponent<Animator>().runtimeAnimatorController = sticker.img[x];
                    }

                }
                
                
                this.RefEquipAnim();
            }
        }
    }

    public void SetEquip(Equip equip){
        this.equip = equip;
    }
    public void SetEquip(int value, bool unequip, bool sound=true){

        if(value>=0&&value<DB_Item.CountEntities){
            var item = DB_Item.Entity(value);

            //장비가 바뀔 경우 없애야할 컨디션 제거
            foreach(Transform transform in transform) {
                if(transform.CompareTag("Condition")) {
                    Condition con = transform.gameObject.GetComponent<Condition>();
                    if(con.NoChangeEquip) con.end(true);
                }
            }

            if(unequip) {
                var e = this.equip.GetType().GetField(item.type);
                e.SetValue(this.equip,-1);

                if(item.weapon != null) { //무기인 경우
                    this.attackType = 1;
                    this.projectile = this.defaultProjectile;
                    this.attackRange = this.defaultRange;
                    
                    this.attackCooltime = 1000;
                    this.attackRapid = 1;
                    this.attackCount = 1;
                    this.attackTerm = 0;

                    this.ammo = 0;
                    this.ammoNow = 0;
                    this.reloadTime = 0;
                    this.reloadSound = null;

                    
                }
                else{
                    
                }
                
                var se = this.equipSkin.GetType().GetField(item.type);
                int skinNo = (int)se.GetValue(this.equipSkin);
                if(skinNo==-1){
                    
                    Sticker sticker = Global.data.stickerData.stickerRow[item.sticker].sticker[this.equipSkin.gender];
                    for(int x=0;x<sticker.stickType.Length;x++){
                        GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                        part.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Assets/Resources/equip_empty");
                    }
                }

                
            } else {
                var e = this.equip.GetType().GetField(item.type);
                int _e = (int)e.GetValue(this.equip);
                

                if(_e!=-1){ //착용중인 아이템이 있을 경우 벗기 먼저
                    this.SetEquip(_e,true,false);
                }

                e.SetValue(this.equip,value);
                
                if(item.weapon != null) { //무기인 경우
                    this.attackType = item.weapon.attackType;
                    this.projectile = item.weapon.projectile;
                    this.attackRange = item.weapon.range;

                    this.attackCooltime = item.weapon.cooltime;
                    this.attackRapid = item.weapon.rapid;
                    this.attackCount = item.weapon.count;
                    this.attackTerm = item.weapon.attackTerm;

                    this.ammo = item.weapon.ammo;
                    this.ammoNow = 0;
                    this.reloadTime = item.weapon.reloadTime;
                    this.reloadSound = item.weapon.reloadSound;
                    
                }
                else{
                }

                var se = this.equipSkin.GetType().GetField(item.type);
                int skinNo = (int)se.GetValue(this.equipSkin);
                if(skinNo==-1){
                    Sticker sticker = Global.data.stickerData.stickerRow[item.sticker].sticker[this.equipSkin.gender];
                    for(int x=0;x<sticker.stickType.Length;x++){
                        GameObject part = this.image.transform.Find(sticker.stickType[x]).gameObject;
                        part.GetComponent<Animator>().runtimeAnimatorController = sticker.img[x];
                    }
                }
                
            }
            this.SetStatus("ref",true);
            this.SetShotTarget(this.shotTarget);
        }
    }

    public void SetAttack(int attackType){
        this.upperBody.SetInteger("attack",attackType);
        this.lowerBody.SetInteger("attack",attackType);
        this.arm.SetInteger("attack",attackType);
        this.head.SetInteger("attack",attackType);

        this.SetEquipAnimation("attack",attackType);

    }


    public override void SetStatus(string status, bool value){
        SetStatus(status,value,0f,0);
    }
    public override void SetStatus(string status, float fValue){
        SetStatus(status,false,fValue,0);
    }
    public override void SetStatus(string status, int iValue){
        
        SetStatus(status,false,0f,iValue);
    }
    public override void SetStatus(string status, int iValue, bool value){
        SetStatus(status,value,0f,iValue);
    }
    public override void SetStatus(string status, bool value,float fValue,int iValue){
        if(status == "attack") {
            this._attack = value;
            this.attackTick = Time.time * 1000;
            
           
            if(value){
                if(this.attackType<=2){
                    this.SetAttack(UnityEngine.Random.Range(1,3));
                }
                else{
                    this.SetAttack(this.attackType);
                }
            }
            else {
                this.SetAttack(0);
                //공격을 끝내면 픽스를 끈다.
                this.fixedTarget = false;
            }
            
            
        }
        else if(status == "move") {
            this.upperBody.SetBool(status,value);
            this.lowerBody.SetBool(status,value);
            this.arm.SetBool(status,value);
            this.head.SetBool(status,value);
            this.SetEquipAnimation(status,value);
            this.move = value;
        }
        else if(status == "ref") {
            this.upperBody.SetTrigger(status);
            this.lowerBody.SetTrigger(status);
            this.arm.SetTrigger(status);
            this.head.SetTrigger(status);
            this.SetEquipAnimation(status);
        }
        else if(status == "death") {
            this.upperBody.SetBool(status,value);
            this.lowerBody.SetBool(status,value);
            this.arm.SetBool(status,value);
            this.head.SetBool(status,value);
            this.SetEquipAnimation(status,value);
        }
        else if(status == "jump") {
            if(this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("idle")||this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("shooting_idle")||this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("move"))
            {
                this.upperBody.SetTrigger(status);
                this.lowerBody.SetTrigger(status);
                this.arm.SetTrigger(status);
                this.head.SetTrigger(status);
                this.SetEquipAnimation(status);
            }
        }
        else if(status == "damaged") {
            if(this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("idle")||this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("shooting_idle")||this.upperBody.GetCurrentAnimatorStateInfo(0).IsName("move"))
            {
                this.upperBody.SetTrigger(status);
                this.lowerBody.SetTrigger(status);
                this.arm.SetTrigger(status);
                this.head.SetTrigger(status);
                this.SetEquipAnimation(status);
            }
        }
        else if(status == "attackSpeed") {
            this.upperBody.SetFloat(status,fValue);
            this.lowerBody.SetFloat(status,fValue);
            this.arm.SetFloat(status,fValue);
            this.head.SetFloat(status,fValue);
            this.SetEquipAnimation(status,fValue);
        }
        else if(status == "motionStart"){
            if(iValue==100){
                this.upperBody.SetTrigger("reload");
                this.lowerBody.SetTrigger("reload");
                this.arm.SetTrigger("reload");
                this.head.SetTrigger("reload");
                this.SetEquipAnimation("reload");
            }
            else{
                this.upperBody.SetInteger("motionStart",iValue);
                this.lowerBody.SetInteger("motionStart",iValue);
                this.arm.SetInteger("motionStart",iValue);
                this.head.SetInteger("motionStart",iValue);
                this.SetEquipAnimation("motionStart",iValue);
                this.motionStartTime = Time.time * 1000 + this.GetAnimTime();
            }
            
        }
        else if(status == "motion"){
            this.upperBody.SetInteger("motion",iValue);
            this.lowerBody.SetInteger("motion",iValue);
            this.arm.SetInteger("motion",iValue);
            this.head.SetInteger("motion",iValue);
            this.SetEquipAnimation("motion",iValue);
            this.motionTime = Time.time * 1000 + this.GetAnimTime();
        }
        else if(status == "motionEnd"){
            this.upperBody.SetInteger("motionEnd",iValue);
            this.lowerBody.SetInteger("motionEnd",iValue);
            this.arm.SetInteger("motionEnd",iValue);
            this.head.SetInteger("motionEnd",iValue);
            this.SetEquipAnimation("motionEnd",iValue);
            this.motionEndTime = Time.time * 1000 + this.GetAnimTime();
        }

    }

    private float GetAnimTime(){
        float coolTime = this.attackCooltime /  (1+this.rStat.attSpeedInc);
        if(this.animSpeed > coolTime)
            return coolTime;
        else
            return this.animSpeed;
    }

    public override Deal MakeDeal(){
        return this.MakeDeal(false);
    }
    public override Deal MakeDeal(bool isSkill){
        Deal deal = new Deal();
        deal.att = Calc.ResultStat(this.rStat,"att");
        if(this.attackType<=2) deal.att += Calc.ResultStat(this.rStat,"closeAtt");
        else deal.att += Calc.ResultStat(this.rStat,"rangeAtt");
        if(isSkill) deal.sat = Calc.ResultStat(this.rStat,"sat");
        deal.cat = Calc.ResultStat(this.rStat,"cat");
        deal.criticalRate = this.rStat.criticalRate;

        return deal;
    }

    public void SetEquipAnimation(string status,float value){
        SetEquipAnimation(status,"float",false,value);
    }
    public void SetEquipAnimation(string status,bool value){
        SetEquipAnimation(status,"bool",value,0f);
    }
    public void SetEquipAnimation(string status){
        SetEquipAnimation(status,"trigger",false,0f);
    }
    public void SetEquipAnimation(string status, int value){
        SetEquipAnimation(status,"int",false,0f,value);
    }
    public void SetEquipAnimation(string status, string type,bool bValue,float fValue,int iValue=0){
        if(status=="attack"){
            float multiplier = 1.0f;
            float coolTime = this.attackCooltime /  (1+this.rStat.attSpeedInc);

            if(this.animSpeed > coolTime)
                multiplier = this.animSpeed/(coolTime);
            
            
            SetStatus("attackSpeed",multiplier);
        }
        foreach(GameObject anim in this.equipAnim){
            switch(type){
                case "trigger":
                    anim.GetComponent<Animator>().SetTrigger(status);
                break;
                case "bool":
                    
                    anim.GetComponent<Animator>().SetBool(status,bValue);
                break;
                case "float":
                    anim.GetComponent<Animator>().SetFloat(status,fValue);
                break;
                case "int":
                    
                    anim.GetComponent<Animator>().SetInteger(status,iValue);
                break;
            }
        }
    }
}
