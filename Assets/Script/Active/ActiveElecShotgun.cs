using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveElecShotgun : Active
{
    [SerializeField]
    private GameObject projectile;
    // Start is called before the first frame update

    private float projectileTerm = 800f;
    private float projectileTime = 0f;
    private float cockTime = 0f;

    void Start()
    {
        base.Start();

        projectileTime = Time.time * 1000;
        cockTime = Time.time * 1000 - (projectileTerm/2f);
        
        lifeTime = activeSpec.usingTime;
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
            ownerActor.PlayBulletShell(true);
        }
        if(cockTime + projectileTerm < now){
           
            cockTime = now;
        }
    }

    void Shot(){
        var b = Instantiate(projectile, transform.position, Quaternion.identity);

        Projectile call = b.GetComponent<Projectile>();

        
        call.Owner = this.ownerActor;
        call.lifetime = Random.Range(1500,2500);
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
        call.TargetPos += new Vector3(Random.Range(-10f,10f),Random.Range(-100f,100f),0);
        
        call.deal = this.MakeDeal();

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }
        
        b.transform.position = ownerActor.AttackPoint.transform.position;
        b.transform.Translate(0,-8,0);
    }

}
