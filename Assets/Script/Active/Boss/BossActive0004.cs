using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BossActive0004 : Active
{
    private GameObject target;
    [SerializeField]
    private GameObject projectile;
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
                if(shot>=5){
                    this.end();
                    this.shotTime=0f;
                }
                else{
                    float rate = (float)(shot+1)/5f;
                    rate = 1f-rate;

                    this.shotTime = now;
                    shot++;

                    //발사체 소환
                    Vector3 pos = this.transform.position;


                    Vector3 v = new Vector3(rate*350f,0f,0f);

                    for(int i=0;i<count;i++){


                        var b = Instantiate(this.projectile, pos+v, Quaternion.identity);
                        Projectile call = b.GetComponent<Projectile>();
                        

                        if(activeSpec.condition!=null){
                            for(int x=0;x<activeSpec.condition.Length;x++){
                                call.Condition = activeSpec.condition[x];
                            }
                        }
                        
                        call.Owner = this.ownerActor;

                        call.deal = this.MakeDeal();


                        v = Quaternion.Euler(0,0,-360/count) * v;
                    }
                    
                }
                
            }
        }
        
        
    }

    
}
