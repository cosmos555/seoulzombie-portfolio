using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveProjectileShot : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update
    [SerializeField]
    private int projectileLifetime = 3000;

    [SerializeField]
    private Vector3 startPos,targetPos;


    void Start()
    {
        base.Start();
        
        startPos.x *= this.ownerActor.dir;
        targetPos.x *= this.ownerActor.dir;
        
        var b = Global.poolManager.GetObject(projectile);

        Projectile call = b.GetComponent<Projectile>();

        call.transform.position = this.ownerActor.transform.position+startPos;

        call.Owner = this.ownerActor;
        call.lifetime = projectileLifetime;
        call.dir = this.ownerActor.dir;
        call.TargetPos = this.ownerActor.transform.position + startPos;
        call.TargetPos += targetPos;//new Vector3(420*call.dir,0f,0f);
        

        call.deal = this.MakeDeal();

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }

        call.Init();

        this.end();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();


    }
    

}
