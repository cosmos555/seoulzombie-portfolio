using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0124 : Active
{
    private int _cnt = 0;
    private int count;

    private float tick = 200f;
    private float tickTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        this.count = Mathf.FloorToInt(this.activeSpec.count);
        
        tick = this.activeSpec.usingTime/this.count;
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        float now = Time.time * 1000;

        if(now - tickTime > tick)
        {
            if(_cnt<count){
                GameObject target = this.ownerActor.target;

                if(target!=null){
                    Vector3 dir = GetTargetPos() - this.ownerActor.transform.position;
                    dir = Quaternion.Euler(0,0,Random.Range(-45f,45f)) * dir;
                    Global.soundManager.Play("Whoosh");


                    this.ownerActor.transform.DOLocalMove(GetTargetPos(),tick/2000f).OnComplete(()=>{
                        this.ownerActor.Push(dir,15);
                        this.Hit(target);
                    });
                }

                _cnt++;
            }
            else{
                this.end();
            }
            tickTime = now;
        }

        
    }

    
}
