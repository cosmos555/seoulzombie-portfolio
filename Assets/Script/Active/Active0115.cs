using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0115 : Active
{
    private GameObject target;
    [SerializeField]
    private string projectile;
    private int count;
    private int shot = 0;
    private float shotTime = 0f;
    [SerializeField]
    private float term = 0.05f;
    private int dir=0;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        this.shotTime = Time.time * 1000;

        this.count = Mathf.FloorToInt(this.activeSpec.count);

        this.dir = this.ownerActor.dir;
        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

        float now = Time.time * 1000;

        if(this.target!=null){
            this.transform.position = this.target.transform.position;
        }

        if(this.shotTime!=0f){
            if(this.shotTime + (this.term*1000f) < now){
                if(shot>=count){
                    this.end();
                    this.shotTime=0f;
                }
                else{
                    float rate = (float)shot/(float)count;

                    this.shotTime = now;
                    shot++;

                    //발사체 소환
                    Vector3 pos = this.transform.position;

                    pos.x += (rate * 240f+30f) * this.dir;
                    
                    pos.y += Random.Range(-60f,60f);
                    var b = Global.poolManager.GetObject(projectile);
                    Projectile call = b.GetComponent<Projectile>();
                    call.transform.position = pos;
                    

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
        }
        
        
    }

    
}
