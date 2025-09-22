using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Projectile : MonoBehaviour
{
    public int dir = 1;
    public Deal deal;
    public int damageRange = 5;
    public int penetration = 3;
    public int lifetime = 1000;
    public int range = 250;
    public int speed = 600;
    public float dRange = 0f;
    public string type = "bullet";

    [SerializeField]
    private float cameraShake = 0f;

    private string poolName = "";

    [SerializeField]
    private int bounce = 0;
    private int _bounce = 0;
    

    [SerializeField]
    private float push = 0f;
    [SerializeField]
    private float timeOfEnd = 0f;
    private float endTime = 0f;

    private bool end = false;
    private bool destroyed = false;

    [SerializeField]
    private Ease ease = Ease.Linear;
    
    [SerializeField]
    private string fixedTargetTag = null;
    
    [SerializeField]
    private bool fixedTag=false,rightDirection = false,smoothAppear = false,smoothDisappear = false;            //총알은 스무스 없앰

    [SerializeField]
    private string soundName,explosionName,hitSoundName;

    private Vector3 targetPos = Vector3.zero;
    public Vector3 TargetPos{
        get{
            return this.targetPos;
        }
        set{
            this.targetPos = value;
        }
    }

    [SerializeField]
    private ParticleSystem hitEffect;

     
    private GameObject target;
    public GameObject Target{
        get{
            return this.target;
        }
        set{
            this.target = value;
        }
    }
    
    [SerializeField]
    private bool silence = false;
    public bool Silence{
        set{
            this.silence = value;
        }
    }

    [SerializeField]
    private GameObject image,light,shadow;
    public GameObject Image{
        get{
            return this.image;
        }
        set{
            this.image = value;
        }
    }
    public GameObject Shadow{
        get{
            return this.shadow;
        }
        set{
            this.shadow = value;
        }
    }

    [SerializeField]
    private ConditionData condition;
    public ConditionData Condition{
        set{
            this.condition = value;
        }
    }

    public int damageTerm = 10;

    [SerializeField]
    private Actor owner;
    public Actor Owner{
        get{
            return owner;
        }
        set{
            owner = value;
        }
    }

    private int _penetration = 0;
    private float move_tick;
    private float birth_time;
    private float damageTick = 0.0f;
    private float yForce = 20.0f;
    private Vector3 startPos;
    private Vector3 vDir;
    private List<Collider2D> triggerList = new List<Collider2D>();
    private List<GameObject> bounceList = new List<GameObject>();
    private float lightIntensity;
    // Start is called before the first frame update

    
    void Start()
    {

        
        if(this.light!=null) this.lightIntensity = this.light.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity;

        
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
        else{
            Init(false);
        }
        
        
    }

    public void Init(){
        Init(false);
    }
    public void Init(bool first){
        if(!silence) Global.soundManager.Play(soundName);
        destroyed = false;
        end = false;
        endTime = 0f;

        this.move_tick = Time.time * 1000;
        this.birth_time = Time.time * 1000;

        this._penetration = 0;
        this.triggerList = new List<Collider2D>();

        if(this.bounce>0) this._bounce = 0;
        
        this.startPos = transform.position;
        if(this.image!=null) {
            this.image.SetActive(true);
            this.Image.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        if(this.shadow!=null) {
            this.shadow.SetActive(true);
            this.Shadow.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }

        
        if(this.rightDirection){
            if(this.owner != null){
                if(this.owner.target != null){
                    this.startPos = this.owner.transform.position;
                }
            }
        }
        if(!first){
            if(cameraShake>0f){
                Global.mainCamera.Shake = cameraShake;
            }
        }
        switch(this.type)
        {
            case "bullet":
                if(this.light!=null) this.light.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity=this.lightIntensity;

                //총알 방향 조정
                if(this.targetPos != Vector3.zero) {
            
                    this.targetPos += new Vector3(Random.Range(-this.dRange,this.dRange),Random.Range(-this.dRange,this.dRange),0f);

                    this.vDir = this.targetPos - this.startPos;
                    this.vDir = this.vDir.normalized;

                    transform.DOMove(this.startPos+(this.vDir * this.speed *(lifetime/1000f)),lifetime/1000f).SetEase(ease).OnComplete(()=>{
                        end = true;
                    });

                    if(this.image!=null){
                        if(this.vDir.x<0)
                            this.image.transform.rotation = Quaternion.Euler(0, 0, Vector3.Angle(new Vector2(0,1),this.vDir));
                        else
                            this.image.transform.rotation = Quaternion.Euler(0, 0,-Vector3.Angle(new Vector2(0,1),this.vDir));

                        if(this.shadow!=null){
                            this.shadow.transform.rotation = this.image.transform.rotation;
                        }   
                    }
                    else{
                        if(this.vDir.x<0)
                            transform.rotation = Quaternion.Euler(0, 0, Vector3.Angle(new Vector2(0,1),this.vDir));
                        else
                            transform.rotation = Quaternion.Euler(0, 0,-Vector3.Angle(new Vector2(0,1),this.vDir));
                        
                    }
                }
            break;
            case "circle":
            break;
            case "flame":
                transform.localScale = new Vector3(0.5f,0.5f,0.5f);
                transform.DOMove(targetPos,lifetime/1000f).OnComplete(()=>{
                    end = true;
                });

                transform.DOScale(new Vector3(Random.Range(0.9f,1.1f),Random.Range(0.9f,1.1f),1f),lifetime/1000f);
            break;
            case "explosion":
            break;
            case "grenade":
                if(this.target != null) targetPos = this.target.transform.position;
            
                transform.DOMove(targetPos,lifetime/1000f).SetEase(Ease.OutCubic).OnComplete(()=>{
                    end = true;
                });
                //Local
                this.image.transform.DOLocalMove(new Vector3(0f,3.5f,0f),lifetime*0.25f/1000f).SetEase(Ease.OutCubic).OnComplete(()=>{
                    this.image.transform.DOLocalMove(new Vector3(0f,0f,0f),lifetime*0.65f/1000f).SetEase(Ease.OutBounce);
                });
            break;
            case "missile":
                this.startPos = new Vector3(this.image.transform.localPosition.x,this.image.transform.localPosition.y,this.image.transform.localPosition.z);
                this.image.transform.DOLocalMove(new Vector3(0f,0f,0f),lifetime/1000f).SetEase(Ease.InQuart).OnComplete(()=>{
                    this.image.transform.localPosition = this.startPos;
                    endObject();
                });
            break;
            case "aircraft":
                this.image.transform.DOLocalMove(new Vector3(0f,0f,0f),lifetime/1000f).SetEase(Ease.InQuart).OnComplete(()=>{
                
                });
            break;
            case "bottom":
                transform.DOMove(targetPos,lifetime/1000f).SetEase(this.ease).OnComplete(()=>{
                });

                if(smoothAppear){
                    transform.localScale = new Vector3(0f,0f,0f);
                    transform.DOScale(new Vector3(1f,1f,1f),0.2f);
                }
            break;
            case "rocket":
                Vector3 diff = targetPos - transform.position;
                float length = Vector3.Magnitude(diff);
                diff = diff * 0.3f;
                diff = Quaternion.Euler(0,0,Random.Range(-10f,10f)) * diff;
                Vector3 mid = transform.position + diff;

                transform.DOMove(targetPos,(length)/(lifetime)).SetEase(Ease.InQuart).OnComplete(()=>{
                    end = true;
                });
            break;
        }
     
    }

   
    // Update is called once per frame
    void Update()
    {
        var now = Time.time * 1000;

        if(end) endObject();

        if(this.endTime>0f){

            if(this.endTime + this.timeOfEnd < now)
                end = true;
        }
        else{
            switch(this.type){
                case "bullet":
                    var dist = Vector2.Distance(this.startPos,transform.position);

                    if(dist>this.range)
                    {
                        this.endTime = now;
                    }
                break;
                case "circle":
                    if(this.owner!=null)
                        this.transform.position = this.owner.transform.position;
                    this.image.transform.Rotate(0f,0f,360f*Time.deltaTime);
                    this.shadow.transform.Rotate(0f,0f,360f*Time.deltaTime);
                break;
                case "flame":
                break;
                case "explosion":
                break;
                case "grenade":
                break;
                case "missile":
                break;
                case "aircraft":
                break;
                case "bottom":
                    if(this.damageTerm>0f){
                        if(now-this.damageTick > this.damageTerm){
                            for(int i = 0; i < triggerList.Count; i++){
                                if(triggerList[i]==null) continue;
                                var monster = triggerList[i].gameObject.GetComponent<Actor>();
                                if(monster.hp>0){
                                    
                                    
                                    this.Hit(monster);
                                }
                                
                            }
                            this.damageTick = now;
                        }
                    }
                    if(now-this.birth_time > this.lifetime){
                        end=true;
                    }
                break;
                case "rocket":
                    if(this.targetPos != Vector3.zero) {
                        this.vDir = this.targetPos - this.transform.position;
                        this.vDir = this.vDir.normalized;

                        float vdr = Random.Range(-this.dRange,this.dRange);
                        
                        if(this.vDir.x<0)
                            transform.rotation = Quaternion.Euler(0, 0, Vector3.Angle(new Vector2(0,1),this.vDir));
                        else
                            transform.rotation = Quaternion.Euler(0, 0,-Vector3.Angle(new Vector2(0,1),this.vDir));
                        
                        transform.Rotate(0,0,vdr);
                    }
                break;
            }
            
        }
        

        if(this.lifetime>0f){
            if(now - this.birth_time > this.lifetime) this.endTime = now;
        }

        //튕기는 오브젝트 밖으로 안나가게
        if(this.transform.position.y<Calc.mapMinY || this.transform.position.y>Calc.mapMaxY)
        {
            this.BounceIt();
        }
        
    }

    void BounceIt(){
        if(this.bounce>0){  //튕기는 발사체의 경우
            if(this.bounce>this._bounce){
                this._bounce++;

                GameObject[] zList = GameObject.FindGameObjectsWithTag("Monster");
                float minRange = 999999999f;
                Actor bTarget = null;
                foreach(GameObject zom in zList){
                    Actor zomActor = zom.GetComponent<Actor>();
                    if(zomActor.hp>0){
                        float dist = Vector3.Distance(this.transform.position,zom.transform.position);
                        if(dist<minRange){
                            minRange = dist;
                            bTarget = zomActor;
                        }
                    }
                }
                if(bTarget!=null){
                    this.startPos = this.transform.position;
                    if(bTarget.TargetPoint!=null){
                        this.targetPos = bTarget.TargetPoint.transform.position;
                    }
                    else{
                            this.targetPos = bTarget.transform.position;
                    }

                    DOTween.Kill(transform);
                    this.vDir = this.targetPos - this.startPos;
                    this.vDir = this.vDir.normalized;
                    transform.DOMove(this.startPos+(this.vDir * this.speed *(lifetime/1000f)),lifetime/1000f).SetEase(ease).OnComplete(()=>{
                        end = true;
                    });
                }
                
            }
            else this.endTime = Time.time * 1000;
        }
    }

    public void OnParticleSystemStopped()
    {
        this.endTime = Time.time * 1000;
    }

    void endObject(){
        if(!destroyed){
            
            
            if(this.light!=null) this.light.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity=0f;

            if(this.image!=null) this.image.SetActive(false);
            if(this.shadow!=null) this.shadow.SetActive(false);
            DOTween.Kill(transform);

            if(hitEffect != null){
                if(this.hitEffect.isPlaying) return;
            }

            if(this.explosionName != ""){
                Projectile expl = Global.poolManager.GetObject(this.explosionName).GetComponent<Projectile>();
                expl.transform.position = transform.position;
                expl.deal = this.deal;   //폭발에 딜값 전달하기
                expl.Owner = this.owner;//오너도 전달
                expl.Condition = this.condition;//컨디션도 전달
                expl.Init();
            }
            if(smoothDisappear){
                transform.DOScale(new Vector3(0f,0f,0f),0.2f).OnComplete(()=>{
                    if(poolName!="")
                        Global.poolManager.ReturnObject(poolName,gameObject);
                    else
                        Destroy(gameObject);
                });
            }
            else {
                if(poolName!="")
                    Global.poolManager.ReturnObject(poolName,gameObject);
                else
                    Destroy(gameObject);
            }

            destroyed = true;
        }
        
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.isTrigger)
        {
            if(this.type=="bottom"){
            
                if(this.triggerList.Contains(other))
                {
                    //add the object to the list
                    this.triggerList.Remove(other);
                }
            }
        }
        else{
            if(this.type=="bullet"){
                if(this.triggerList.Contains(other))
                {
                    //add the object to the list
                    this.triggerList.Remove(other);
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.isTrigger)
        {
            if(this.endTime==0f){

                string targetTag = "Monster";
                if(this.owner!=null){
                    if(this.owner.tag == "Monster") targetTag = "Player";
                }
                
                if(this.fixedTag) targetTag = this.fixedTargetTag;
                if (other.gameObject.tag == targetTag){
                    if(this.type=="bullet"){
                        var target = other.gameObject.GetComponent<Actor>();
                        if(target.hp>0){
                            if(this.penetration!=0){
                                this._penetration++;
                                if(this._penetration >= this.penetration){
                                    this.endTime = Time.time * 1000;
                                }
                            }
                            this.Hit(target,transform.position);

                            this.BounceIt();
                        }
                    }
                    else if(this.type=="circle"){
                        var target = other.gameObject.GetComponent<Actor>();
                        if(target.hp>0){
                            this.Hit(target);
                        }
                    }
                    else if(this.type=="explosion" || this.type=="flame"){
                        if(!this.triggerList.Contains(other))
                        {
                            //add the object to the list
                            this.triggerList.Add(other);
                            this.Hit(other.gameObject.GetComponent<Actor>());
                        }
                    }
                    else if(this.type=="bottom"){
                        if(!this.triggerList.Contains(other))
                        {
                            this.triggerList.Add(other);
                        }
                    }

                
                    if(this.condition.no !=0){//부여받은 컨디션이 있을 경우
                        
                        Calc.AddCondition(other.gameObject,this.condition);
                    }
                }
            }
        }
        else{
            if(this.type=="bullet"){
                if(!this.triggerList.Contains(other))
                {
                    this.triggerList.Add(other);
                }
            }
        }
        
    }
    void Hit(Actor target){
        Hit(target,Vector3.zero);
    }
    void Hit(Actor target,Vector3 pos){
        Deal rDeal = this.deal;

        if(this.owner!=null){ 
            Stat oStat = this.owner.rStat;
            if(oStat.aat>0){
                Deal aat = new Deal();
                aat.att = -oStat.aat;
                this.owner.hit(aat);
            }
            if(target.gameObject.tag == "Monster")
            {
                if(target.target == null){
                    target.attack = true;
                    target.target = this.owner.gameObject;
                }
            }
        }

        if(this.hitEffect!=null){
            this.hitEffect.Play();
        }
        
        if(pos==Vector3.zero) target.hit(rDeal);
        else target.hit(rDeal,transform.position);

        
        if(this.push>0){
            if(this.type=="bullet"){
                if(this.owner!=null){
                    target.Push(target.transform.position - this.owner.transform.position,this.push);
                }
                else target.Push(this.vDir,this.push);
            }
            else if(this.type=="explosion"){
                target.Push(target.transform.position - this.transform.position,this.push);
            }
            else{
                if(this.owner!=null){
                    target.Push(target.transform.position - this.owner.transform.position,this.push);
                }
                else 
                {
                    target.Push(target.transform.position - this.transform.position,this.push);
                }
                
            }
        }
        
    }
}
