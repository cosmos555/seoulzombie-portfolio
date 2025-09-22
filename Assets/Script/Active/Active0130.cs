using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0130 : Active
{
    private GameObject target;
    [SerializeField]
    private string projectile;
    private float shotTime = 0f;
    [SerializeField]
    private float term = 0.025f;
    private int dir=0;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        this.shotTime = Time.time * 1000;


        this.dir = this.ownerActor.dir;
        if(this.ownerActor.Type == "player")
        {
        
            this.ownerActor.SetStatus("attackSpeed",4f);
        }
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
                

                    this.shotTime = now;
          

                    //발사체 소환
                    Vector3 pos = this.transform.position;

                    pos.x += Random.Range(-40f,40f);
                    
                    pos.y += Random.Range(-40f,40f);

                    
                    var b = Global.poolManager.GetObject(projectile);
                    Projectile call = b.GetComponent<Projectile>();
                    call.transform.position = pos;
                    
                    call.TargetPos = pos;

                    Vector3 v = new Vector3(1f,0f,0f);

                    v = Quaternion.Euler(0,0,Random.Range(0f,360f)) * v;

                    call.TargetPos+=v;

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
        
        Vector3 scale = this.transform.localScale;
        scale.x = this.ownerActor.dir;
        this.transform.localScale = scale;
    }

    
}
