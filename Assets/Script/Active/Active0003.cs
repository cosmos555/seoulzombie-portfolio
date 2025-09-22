using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0003 : Active
{
    [SerializeField]
    private GameObject projectile;
    // Start is called before the first frame update

    private float projectileTerm = 100f;
    private float projectileTime = 0f;
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

        float now = Time.time * 1000;

        if(projectileTime + projectileTerm < now){
            var b = Instantiate(projectile, transform.position, Quaternion.identity);

            Projectile call = b.GetComponent<Projectile>();

            projectileTime = now;
            call.Owner = this.ownerActor;
            call.lifetime = Random.Range(1500,2500);
            call.dir = this.ownerActor.dir;
            call.TargetPos = new Vector3(0,0,0);
            call.TargetPos += this.ownerActor.transform.position;
            
            if(ownerActor.target!=null){
                Vector3 dir = ownerActor.target.transform.position - call.TargetPos;
                call.TargetPos += dir.normalized*300f;
            }
            else{
                call.TargetPos += new Vector3(300*call.dir,32,0);
            }
            
            call.deal = this.MakeDeal();

            if(activeSpec.condition!=null){
                for(int x=0;x<activeSpec.condition.Length;x++){
                    call.Condition = activeSpec.condition[x];
                }
            }
            
            b.transform.position = ownerActor.AttackPoint.transform.position;
        }


    }
}
