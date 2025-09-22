using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Condition : MonoBehaviour
{
    public int level=1;
    public string name;
    public string type;
    public int no;
    public Sprite icon;
    public DOTDeal[] deal;
    public DOTDeal[] lDeal;
    public DOTDeal[] mDeal;
    public Stat stat;
    public Stat lStat;
    public Stat mStat;
    public GameObject owner;
    public float lifeTime = 1000;

    [SerializeField]
    private bool provocation = false,fastReload = false;

    private int _reloadTime = 0;

    private GameObject maker;
    public GameObject Maker{
        set{
            maker = value;
        }
        get{
            return maker;
        }
    }
    private GameObject _target;
    
    [SerializeField]
    private int attackRange = 0;
    [SerializeField]
    private string projectile;
    private string _projectile;
    private Actor actor;
    [SerializeField]
    private bool inevitable = false;
    [SerializeField]
    private bool promise = false;
    [SerializeField]
    private bool stun = false;
    [SerializeField]
    private bool changeWeapon = false;


    // weapon관련은 player전용
    [SerializeField]
    private Weapon weapon;
    private Weapon _weapon;

    [SerializeField]
    private bool noChangeEquip = false;
    public bool NoChangeEquip{
        get{
            return noChangeEquip;
        }
    }
    
    private float endTime;
    public float EndTime{
        set{
            endTime = value;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        this.endTime = (Time.time * 1000) + lifeTime;
        this.owner = transform.parent.gameObject;
        this.actor = this.owner.GetComponent<Actor>();


        //도발일 경우
        if(this.provocation){   //타겟을 저장
            this._target = this.actor.target;
        }

        foreach(Transform transform in transform.parent) {
            if(transform.CompareTag("Condition")) {
                if(gameObject != transform.gameObject){
                    Condition con = transform.gameObject.GetComponent<Condition>();
                    if(con.no == this.no){  //같은 컨디션 없애기
                        con.EndTime = endTime;
                        Destroy(gameObject);
                        return;
                    }
                }
            }
        }
        this.actor.conditionBar.GetComponent<ConditionBar>().AddIcon(no,icon);

        for(int x=0;x<this.deal.Length;x++){
            this.lDeal[x].deal = Calc.MulDeal(this.lDeal[x].deal,(float)(level-1));
            this.deal[x].deal = Calc.SumDeal(this.deal[x].deal,this.lDeal[x].deal);
            this.deal[x].deal = Calc.MinDeal(this.deal[x].deal,this.mDeal[x].deal);
        }
        

        this.lStat = Calc.MulStat(this.lStat,(float)(level-1));
        this.stat = Calc.SumStat(this.stat,this.lStat);
        this.stat = Calc.MinStat(this.stat,this.mStat);

        if(this.attackRange>0) this.actor.attackRange += this.attackRange;

        this.actor.aStat = Calc.SumStat(this.actor.aStat,this.stat);

        if(this.projectile != ""){
            this._projectile = this.actor.Projectile;
            this.actor.Projectile = this.projectile;
        }

        if(this.changeWeapon){
            Player player = this.owner.GetComponent<Player>();
            this._weapon = new Weapon();
            this._weapon.cooltime = player.attackCooltime;
            this._weapon.rapid = player.attackRapid;
            this._weapon.count = player.attackCount;
            this._weapon.attackTerm = player.attackTerm;
            player.attackCooltime = this.weapon.cooltime;
            player.attackRapid = this.weapon.rapid;
            player.attackCount = this.weapon.count;
            player.attackTerm = this.weapon.attackTerm;
        }

        if(this.stun) this.actor.Stun = true;

        if(this.fastReload){
            this._reloadTime = this.actor.ReloadTime;
            this.actor.ReloadTime = 100;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float now = Time.time * 1000;
        if(now>=this.endTime){
            this.end(true);
        }
        else{
            if(!this.promise){
                foreach(var _deal in deal){
                    if(_deal.startTime == 0f){
                        _deal.startTime = now - (_deal.term/2f);

                    }
                    else{
                        if(_deal.startTime+_deal.term < now){
                            this.actor.hit(_deal.deal);
                            _deal.startTime = now;
                        }
                    }
                }
            }

            //도발일 경우
            if(this.provocation){
                if(this.maker != null){
                    if(this.actor.target != this.maker){
                        this.actor.target = this.maker;
                    }
                }
            }

            if(this.fastReload){
                this.actor.ReloadTime = 100;
            }
        }
    }

    public void end(){this.end(false);}
    public void end(bool forced){
        if(this.inevitable){
            if(!forced) return;
        }
        if(this.owner!=null){
            if(this.promise){
                foreach(var _deal in deal){
                    this.actor.hit(_deal.deal);
                }
            }


            this.actor.aStat = Calc.SubStat(this.actor.aStat,this.stat);
            this.actor.conditionBar.GetComponent<ConditionBar>().DelIcon(no);

            if(this._projectile != null){
                this.owner.GetComponent<Actor>().Projectile = this._projectile;
            }

            //타겟을 저장했을 경우
            if(this._target != null){
                this.actor.target = this._target;
            }
        }
        if(this.stun) this.actor.Stun = false;

        if(this.attackRange>0) this.actor.attackRange -= this.attackRange;

        if(this.changeWeapon){
            Player player = this.owner.GetComponent<Player>();
            player.attackCooltime = this._weapon.cooltime;
            player.attackRapid = this._weapon.rapid;
            player.attackCount = this._weapon.count;
            player.attackTerm = this._weapon.attackTerm;
        }

        if(this.fastReload){
            this.actor.ReloadTime = this._reloadTime;
        }

        Destroy(gameObject);
    }
}
