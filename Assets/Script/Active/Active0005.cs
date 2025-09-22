using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0005 : Active
{
    [SerializeField]
    private string projectile;
    
    private int count;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        this.count = Mathf.FloorToInt(this.activeSpec.count);

        for(int i=0;i<count;i++){

            var b = Global.poolManager.GetObject(projectile);
            Projectile call = b.GetComponent<Projectile>();
            call.transform.position = this.ownerActor.transform.position;
            call.dir = this.ownerActor.dir;
            float range = 1f;

            range = 20f * i;

            GameObject target = this.ownerActor.target;

            
            if(target!=null){
                
                float y = Random.Range(-range,range);
                Vector3 targetPos = GetTargetPos();
                call.TargetPos = new Vector3(targetPos.x + Random.Range(-range,range),targetPos.y + y,targetPos.y + y);
            }
            else{
                call.TargetPos = this.ownerActor.transform.position;
                float y = Random.Range(-range,range);
                call.TargetPos += new Vector3(200*call.dir + Random.Range(-range,range),y,y);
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
