using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class Minion : Actor
{   

    public string name;
    
    
    private float moveTick = 0;
    private float deathTime = 0;
    private bool _attack = false;


    [SerializeField]
    private GameObject body;
    

    // Start is called before the first frame update
    

    void Awake(){
        if(this.pet){//펫은 하나만
            GameObject[] list = GameObject.FindGameObjectsWithTag("Minion");
        
            foreach(GameObject candidate in list){
                if(candidate.GetComponent<Actor>().Pet){
                        if(candidate!=gameObject) Destroy(candidate);
                }
            }
        }
        
    }
    
    void Start()
    {
        base.Start();
        
        
        this.moveTick = Time.time * 1000;


        if(!this.obj) this.body.GetComponent<Animator>().SetTrigger("attack");

        this.rStat = this.ResultStat();
    }

    public void SetOwner(GameObject own){
        this.owner = own;
        this.ownerActor = own.GetComponent<Actor>();
        this.rStat = this.ResultStat();
    }

    // Update is called once per frame
    void Update()
    {
        if(!Global.pause&&!this.obj)
        {
            base.Update();

            var now = Time.time * 1000;

            bool searchTarget = false;

            if(this.target == null) searchTarget = true;
            else if(!this.pet){
                if(this.target.GetComponent<Actor>().hp<=0) {
                    this.target = null;
                    searchTarget = true;
                }
            }
            else{
                if(this.target == this.owner || this.target.GetComponent<Drop>().eaten) {
                    this.target = null;
                    searchTarget = true;
                }
            }
            

            if(searchTarget){
                if(!this.pet) this.target = this.owner.GetComponent<Actor>().target;
                

                if(this.target==null){
                    
                    if(!this.pet){
                        GameObject[] list = GameObject.FindGameObjectsWithTag("Monster");
                        GameObject target = null;
                        float min_dist=9999999f;
                        foreach(GameObject candidate in list){
                            if(candidate.GetComponent<Actor>().hp>0){
                                float dist = Vector2.Distance(transform.position,candidate.transform.position);
                                if(min_dist>dist){
                                    min_dist = dist;
                                    target = candidate;
                                }
                            }
                            
                        }
                        this.target = target;
                    }
                    else{
                        GameObject[] list = GameObject.FindGameObjectsWithTag("Drop");
                        GameObject target = null;
                        float min_dist=9999999f;
                        foreach(GameObject candidate in list){
                            if(!candidate.GetComponent<Drop>().eaten){
                                float dist = Vector2.Distance(this.transform.position,candidate.transform.position);
                                if(min_dist>dist){
                                    min_dist = dist;
                                    target = candidate;
                                }
                            }
                        }
                        this.target = target;
                        if(this.target==null) this.target = this.owner;
                    }
                    
                }

                if(this.target!=null) this.attack = true;
            }

            if(this.hp<=0){
                if(this.deathTime == 0){
                    this.body.GetComponent<Animator>().SetTrigger("death");
                    this.deathTime = now;


                    this.ClearCondition();
                }
                else{

                    Color bodyColor = this.body.GetComponent<SpriteRenderer>().color;
                    bodyColor.a = 1 - (now-this.deathTime)/5000;
                    this.body.GetComponent<SpriteRenderer>().color = bodyColor;
                    if(now-this.deathTime >= 5000) Destroy(gameObject);
                }
            }
            else{
                if(!this.stun&&!this.obj){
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
    }


    public override void Attack()
    {
        if(this.target != null){
            float now = Time.time * 1000;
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
        if(!this.obj) this.body.GetComponent<Animator>().SetTrigger("damaged");
    }
    
    
    public override void SetStatus(string status, int iValue){
        this.SetStatus(status,true);
    }
    public override void SetStatus(string status, bool value){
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
        var bodyScale = this.body.transform.localScale;
        bodyScale.x = Mathf.Abs(bodyScale.x) * d;
        this.body.transform.localScale = bodyScale;
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
    }
}
