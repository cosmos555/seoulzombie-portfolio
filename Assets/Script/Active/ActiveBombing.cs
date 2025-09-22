using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ActiveBombing : Active
{
    [SerializeField]
    private GameObject aircraft;
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    private float projectileTime = 0f;

    private bool bomb = false;
    private int count = 20;
    private int _count = 0;


    void Start()
    {
        base.Start();

        projectileTime = Time.time * 1000;

        this.transform.position = new Vector3(this.transform.position.x,-50f,this.transform.position.z);

        this.aircraft.transform.DOLocalMove(new Vector3(-5f,0f,0f),lifeTime*0.4f/1000f).SetEase(Ease.OutQuint).OnComplete(()=>{
            bomb = true;
            this.aircraft.transform.DOLocalMove(new Vector3(20f,0f,0f),lifeTime*0.6f/1000f).SetEase(Ease.InQuint).OnComplete(()=>{

            });
        });

        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

        float now = Time.time * 1000;

        if(bomb){
            if(_count<count){
                if(now-projectileTime>(lifeTime*0.6f)/count){
                    Shot();
                    _count++;
                    projectileTime = now;
                }
            }
        }


    }

    void Shot(){
        var b = Global.poolManager.GetObject(projectile);

        Projectile call = b.GetComponent<Projectile>();

        call.transform.position = new Vector3(transform.position.x+Random.Range(-300f,300f),Random.Range(-200f,70f),0f);

        
        call.Owner = this.ownerActor;
        call.lifetime = Random.Range(300,600);
        call.dir = this.ownerActor.dir;
        call.TargetPos = new Vector3(0,0,0);
        call.TargetPos += this.ownerActor.transform.position;
        
        
        call.deal = this.MakeDeal();

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }

        call.Init();
        
        
    }

}
