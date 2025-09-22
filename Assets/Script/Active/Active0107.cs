using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0107 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        GameObject target = this.ownerActor.target;

        if(target!=null){

   
            Vector3 dir = GetTargetPos()-this.ownerActor.transform.position;
            
            
            this.ownerActor.transform.DOLocalMove(GetTargetPos(),0.3f).SetEase(Ease.InBack).OnComplete(()=>{
                this.ownerActor.Push(dir,10);
                this.Hit(target);
                if(target.GetComponent<Actor>().hp<=0){
                    this.ownerActor.active[this.activeNo].remainCoolTime = 500;
                }
            });
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
