using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0146 : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    
    private float projectileTerm = 50f;
    private float projectileTime = 0f;

    [SerializeField]
    private int projLifeTime = 2000,range = 300;
    [SerializeField]
    private bool isShot = true,projSound = true;


    void Start()
    {
        base.Start();

        for(int i=0;i<this.activeSpec.count;i++){
            this.AddProjectile(i);
        }
        this.end();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

    }
    void AddProjectile(int count = 0){
        var b = Global.poolManager.GetObject(projectile);

        Projectile call = b.GetComponent<Projectile>();

        call.transform.position = transform.position;

        projectileTime = Time.time * 1000;
        call.Owner = this.ownerActor;
        call.lifetime = this.projLifeTime;//Random.Range(1500,2500);
        call.range = this.range;
        call.Silence = !this.projSound;
        call.dir = this.ownerActor.dir;
        call.TargetPos = new Vector3(0,0,0);
        call.TargetPos += this.ownerActor.transform.position;
        
        if(this.ownerActor.target!=null){
            
            Actor targetActor = this.ownerActor.target.GetComponent<Actor>();

            if(targetActor.TargetPoint!=null){
                call.TargetPos = targetActor.TargetPoint.transform.position;
                call.TargetPos += new Vector3(0,Random.Range(-10f,10f),0);
            }
            else{
                call.TargetPos = this.ownerActor.target.transform.position;
                call.TargetPos += new Vector3(0,32,0);
            }

        }
        else{
            call.TargetPos += new Vector3(this.range*call.dir,32,0);
        }

        
        call.deal = this.MakeDeal();

        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                call.Condition = activeSpec.condition[x];
            }
        }
        
        b.transform.position = this.ownerActor.AttackPoint.transform.position;
        b.transform.Translate(0,-8,0);

        
        call.Init();

        float deg = 360f/this.activeSpec.count;
        call.Image.transform.Rotate(0f,0f,deg*count);
        call.Shadow.transform.Rotate(0f,0f,deg*count);

        if(isShot) this.ownerActor.PlayBulletShell(true);
        
    }
    public override void ActiveEnd(){
        this.ownerActor.AttackEffect.gameObject.transform.localPosition = new Vector3(0.09f,0f,0f);
    }

}
