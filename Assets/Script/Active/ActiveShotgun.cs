using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveShotgun : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    private float projectileTerm = 800f;
    private float projectileTime = 0f;
    private float cockTime = 0f;

    private int actorRange = 0;

    void Start()
    {
        base.Start();

        
        projectileTerm = (activeSpec.usingTime-100)/activeSpec.count;

        projectileTime = Time.time * 1000;
        cockTime = Time.time * 1000 - (projectileTerm/2f);

        
        lifeTime = activeSpec.usingTime;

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
            for(int i=0;i<8;i++){
                this.Shot();
            }
            projectileTime = now;
            Global.soundManager.Play("Shotgun");
            ownerActor.PlayBulletShell(true);
        }
        if(cockTime + projectileTerm < now){
           
            cockTime = now;
            Global.soundManager.Play("ShotgunCock");
        }
    }

    void Shot(){
        var b = Global.poolManager.GetObject(projectile);

        Projectile call = b.GetComponent<Projectile>();

        call.transform.position = ownerActor.AttackPoint.transform.position;

        
        call.Owner = this.ownerActor;
        call.dir = this.ownerActor.dir;
        call.TargetPos = new Vector3(0,0,0);
        call.TargetPos += this.ownerActor.transform.position;
        
        if(ownerActor.target!=null){
            
            Actor targetActor = ownerActor.target.GetComponent<Actor>();

            if(targetActor.TargetPoint!=null){
                call.TargetPos = targetActor.TargetPoint.transform.position;
                
            }
            else{
                call.TargetPos = ownerActor.target.transform.position;
                call.TargetPos += new Vector3(0,32,0);
            }
        }
        else{
            call.TargetPos += new Vector3(300*call.dir,32,0);
        }
        Vector3 v = call.TargetPos - call.transform.position;

        if(call.dir>0)
            v.Set(Mathf.Abs(v.x),v.y,v.z);
        else
            v.Set(-Mathf.Abs(v.x),v.y,v.z);

        v = Quaternion.Euler(0,0,Random.Range(-15,15f)) * v;
        call.TargetPos = call.transform.position + v;

        
        call.deal = this.MakeDeal();

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }

        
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
