using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0114 : Active
{
    private GameObject target;
    [SerializeField]
    private GameObject image;
    [SerializeField]
    private string projectile;
    private int count;
    private int shot = 0;
    private float shotTime = 0f;

    private float term = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        this.target = this.ownerActor.target;


        this.image.transform.DOScale(new Vector3(5f,5f,5f),0f).OnComplete(()=>{
            this.image.transform.DOScale(new Vector3(1f,1f,1f),1f).SetEase(Ease.OutBounce).OnComplete(()=>{
                this.shotTime = Time.time * 1000;
            });
        });

        this.image.transform.DOLocalMove(new Vector3(Random.Range(-0.3f,0.3f),Random.Range(-0.3f,0.3f),0f),this.term).OnComplete(()=>{
                        
        });

        this.count = Mathf.FloorToInt(this.activeSpec.count);

        this.term = 1.5f/this.count;
        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

        float now = Time.time * 1000;

        if(this.target!=null){
            this.transform.position = GetTargetPos(this.target);
        }

        if(this.shotTime!=0f){
            if(this.shotTime + (this.term*1000f) < now){
                if(shot>=count){
                    this.image.transform.DOScale(new Vector3(0f,0f,0f),1f).SetEase(Ease.OutQuart).OnComplete(()=>{
                        this.end();
                    });
                    
                    this.shotTime=0f;
                }
                else{
                    this.image.transform.DOScale(new Vector3(1.1f,1.1f,1.1f),0f).OnComplete(()=>{
                        this.image.transform.DOScale(new Vector3(1f,1f,1f),this.term*0.4f).SetEase(Ease.OutElastic).OnComplete(()=>{
                            
                        });
                    });

                    this.image.transform.DOLocalMove(new Vector3(Random.Range(-0.3f,0.3f),Random.Range(-0.3f,0.3f),0f),this.term).OnComplete(()=>{
                        
                    });//OutElastic

                    this.shotTime = now;
                    shot++;

                    //발사체 소환
                    var b = Global.poolManager.GetObject(projectile);
                    Projectile call = b.GetComponent<Projectile>();
                    call.transform.position = this.image.transform.position;
                    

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
