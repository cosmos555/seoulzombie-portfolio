using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BossActive0005 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        GameObject target = this.ownerActor.target;

        if(target!=null){
            
            
            this.ownerActor.Image.transform.DOLocalMove(new Vector3(0f,1f,0f),0.5f).SetEase(Ease.OutCirc).OnComplete(()=>{
                this.ownerActor.Image.transform.DOLocalMove(new Vector3(0f,0f,0f),0.5f).SetEase(Ease.InCirc).OnComplete(()=>{
                
                });
            });

            this.ownerActor.transform.DOLocalMove(target.transform.position,1f).SetEase(Ease.InBack).OnComplete(()=>{
                
            });
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
        
    }

    
}
