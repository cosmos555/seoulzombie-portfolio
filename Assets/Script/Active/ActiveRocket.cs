using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveRocket : Active
{
    [SerializeField]
    private string projectile;
    
    private float projectileTerm = 1000f;
    private float projectileTime = 0f;
    private float cockTime = 0f;

    private int actorRange = 0;

    void Start()
    {
        base.Start();

        projectileTime = Time.time * 1000;
        cockTime = Time.time * 1000 - 500f;

        if(this.activeSpec.maxRange!=0){
            this.actorRange = this.ownerActor.attackRange;
            this.ownerActor.attackRange = Mathf.FloorToInt(this.activeSpec.maxRange);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        float now = Time.time * 1000;

        if(projectileTime + projectileTerm < now){
            
            this.Shot();
            
            projectileTime = now;
            Global.soundManager.Play("Launch");
            ownerActor.PlayBulletShell(true);
        }
        if(cockTime + projectileTerm < now){
           
            cockTime = now;
        }

        
    }

    void Shot(){
        var b = Global.poolManager.GetObject(projectile);

        Projectile call = b.GetComponent<Projectile>();
        call.transform.position = ownerActor.AttackPoint.transform.position;
        call.dir = this.ownerActor.dir;
        float range = 1f;

        range = 40f;

        GameObject target = this.ownerActor.target;

        
        if(target!=null){
            Vector3 targetPos = GetTargetPos();
            call.TargetPos = new Vector3(targetPos.x + Random.Range(-range,range),targetPos.y + Random.Range(-range,range),0);
        }
        else{
            call.TargetPos = this.ownerActor.transform.position;
            call.TargetPos += new Vector3(300*call.dir + Random.Range(-range,range),Random.Range(-range,range),0);
        }
        

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }
        
        call.Owner = this.ownerActor;

        call.deal = this.MakeDeal();

        call.Init();
    }

    public override void ActiveEnd(){
        if(this.player != null){
            this.player.SetRange();
        }
        else if(this.actorRange!=0){
            this.ownerActor.attackRange = this.actorRange;
        }
    }

    
}
