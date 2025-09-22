using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0116 : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    [SerializeField]
    private float projectileTerm = 50f;
    private float projectileTime = 0f;

    [SerializeField]
    private int projLifeTime = 2000,range = 300;
    [SerializeField]
    private bool isShot = true,projSound = true;

    private int actorRange = 0;


    void Start()
    {
        base.Start();
        if(this.ownerActor.AttackEffect!=null)
        {
            

            this.ownerActor.AttackEffect.gameObject.transform.position = this.ownerActor.AttackPoint.transform.position;
            this.ownerActor.AttackEffect.gameObject.transform.Translate(9,-5,0);

        }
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
            var b = Global.poolManager.GetObject(projectile);

            Projectile call = b.GetComponent<Projectile>();

            call.transform.position = transform.position;

            projectileTime = now;
            call.Owner = this.ownerActor;
            call.lifetime = this.projLifeTime;//Random.Range(1500,2500);
            call.range = this.range;
            call.Silence = !this.projSound;
            call.dir = this.ownerActor.dir;
            call.TargetPos = new Vector3(0,0,0);
            call.TargetPos += this.ownerActor.transform.position;
            
            if(this.ownerActor.target!=null){
                
                Actor targetActor = this.ownerActor.target.GetComponent<Actor>();

                if(targetActor.TargetPoint!=null){
                    call.TargetPos = targetActor.TargetPoint.transform.position;
                    call.TargetPos += new Vector3(0,Random.Range(-10f,10f),0);
                }
                else{
                    call.TargetPos = this.ownerActor.target.transform.position;
                    call.TargetPos += new Vector3(0,32,0);
                }

            }
            else{
                call.TargetPos += new Vector3(this.range*call.dir,32,0);
            }

            Vector3 v = call.TargetPos - call.transform.position;
            v = Quaternion.Euler(0,0,Random.Range(-5,5f)) * v;
            call.TargetPos = call.transform.position + v;
            
            call.deal = this.MakeDeal();

            if(activeSpec.condition!=null){
                for(int x=0;x<activeSpec.condition.Length;x++){
                    call.Condition = activeSpec.condition[x];
                }
            }
            
            b.transform.position = this.ownerActor.AttackPoint.transform.position;
            b.transform.Translate(0,-8,0);

            
            call.Init();

            if(isShot) this.ownerActor.PlayBulletShell(true);
        }


    }
    public override void ActiveEnd(){
        this.ownerActor.AttackEffect.gameObject.transform.localPosition = new Vector3(0.09f,0f,0f);

        
        if(this.player != null){
            this.player.SetRange();
        }
        else if(this.actorRange!=0){
            this.ownerActor.attackRange = this.actorRange;
        }
    
    }

}
