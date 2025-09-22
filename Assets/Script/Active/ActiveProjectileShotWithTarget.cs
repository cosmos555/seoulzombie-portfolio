using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveProjectileShotWithTarget : Active
{
    
    [SerializeField]
    private string projectile;
    
    [SerializeField]
    private float projectileTerm = 1f,delay=0f;
    private float projectileTime = 0f;
    private float cockTime = 0f;

  
    private int count=1;
    private int _count=0;

    void Start()
    {
        base.Start();


        this.count = Mathf.FloorToInt(this.activeSpec.count);

        projectileTime = Time.time - projectileTerm + delay;
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        float now = Time.time;

        if(now>projectileTime + projectileTerm){
            this.Shot();
            projectileTime = now;

            _count++;
            if(_count>=count) this.end();
        }
        
    }

    void Shot(){

        var b = Global.poolManager.GetObject(projectile);

        if(ownerActor.AttackPoint!=null) 
            b.transform.position = ownerActor.AttackPoint.transform.position;
        else 
            b.transform.position = this.transform.position;
        
        Projectile call = b.GetComponent<Projectile>();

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

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }

        call.Init();
    }

    
}
