using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active : MonoBehaviour
{
    // 시간 관련 상수
    private const int MILLISECONDS_PER_SECOND = 1000; // 밀리초 단위 변환
    public string name;
    public float lifeTime;
    
    [SerializeField]
    protected Actor ownerActor;
    public Actor OwnerActor{
        get{
            return ownerActor;
        }
        set{
            ownerActor = value;
        }
    }
    [SerializeField]
    protected ActiveSpec activeSpec;
    public ActiveSpec ActiveSpec{
        get{
            return activeSpec;
        }
        set{
            activeSpec = value;
        }
    }
    [SerializeField]
    private bool defaultSound = true;
    [SerializeField]
    private string sound;

    public int activeNo;
    protected DB_Active info;
    protected float createTime;
    
    protected Player player = null;
    // Start is called before the first frame update
    protected void Start()
    {
        this.createTime = Time.time * MILLISECONDS_PER_SECOND;
        this.info = DB_Active.Entity(this.activeNo);

        if(defaultSound) Global.soundManager.Play("Skill");
        if(sound!="") Global.soundManager.Play(sound);

        if(this.ownerActor.Type == "player")
        {
            this.player = this.ownerActor.GetComponent<Player>();
        
            this.ownerActor.SetStatus("motion",info.motion);
            player.MotionTime = 0f;
        }
        else{
            this.ownerActor.SetStatus("motion",true);
        }
    }

    // Update is called once per frame
    protected void Update()
    {
        float now = Time.time * MILLISECONDS_PER_SECOND;

        if(this.lifeTime != 0f){
            if(now - this.createTime > this.lifeTime){   //라이프 타임 끝
                this.end();
            }
        }

        if(OwnerActor.hp<=0){       //주인이 죽은 경우
            this.end();
        }
        else{
            if(this.player != null){
                this.ownerActor.SetStatus("motion",info.motion);
            }
        }
        
    }
    public virtual void ActiveEnd(){}
    public void end(){
        ActiveEnd();
        if(this.ownerActor.Type == "player"&&info.motion!=0)
           this.ownerActor.SetStatus("motion",0);
        Destroy(gameObject);
    }
    protected Vector3 GetTargetPos(GameObject target = null){
        if(target==null) target = this.ownerActor.target;
        Vector3 targetPos = Vector3.zero;
        if(target!=null){
            Actor targetActor = target.GetComponent<Actor>();
            if(targetActor.TargetPoint!=null)
                targetPos = targetActor.TargetPoint.transform.position;
            else
                targetPos = targetActor.transform.position;
        }
        return targetPos;
    }
    protected Deal MakeDeal(){
        
        Deal deal = ownerActor.MakeDeal(true);
        deal.att = Convert.ToInt64(deal.att*activeSpec.attRate)+activeSpec.attDamage;
        deal.sat = Convert.ToInt64(deal.sat*activeSpec.satRate)+activeSpec.satDamage;
        deal.cat = Convert.ToInt64(deal.cat*activeSpec.satRate);
        deal.hp = activeSpec.hp;
        deal.mhp = activeSpec.mhp;
        deal.lhp = activeSpec.lhp;
        
        return deal;
    }
    protected void Hit(GameObject target){
        var targetActor = target.GetComponent<Actor>();
        

        targetActor.hit(this.MakeDeal());
    }
}
