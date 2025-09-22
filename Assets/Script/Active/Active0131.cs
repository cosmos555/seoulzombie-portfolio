using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0131 : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    private float projectileTerm = 200f;
    private float projectileTime = 0f;

    private string soundName = "";

    void Start()
    {
        base.Start();
            
        //     //attackEffectPosition = this.ownerActor.AttackEffect.gameObject.transform.position;


        var item = DB_Item.Entity(this.ownerActor.GetComponent<Player>().equip.weapon);
        if(item.subType == "handgun") soundName = "PistolShot";
        else if(item.subType == "rifle") soundName = "RifleShot";
        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

        float now = Time.time * 1000;

        if(projectileTime + projectileTerm < now){

            var b = Global.poolManager.GetObject(projectile);

            Projectile call = b.GetComponent<Projectile>();

            call.transform.position = this.ownerActor.AttackEffect.transform.position;

            Global.soundManager.Play(soundName);

            projectileTime = now;
            call.Owner = this.ownerActor;
            call.lifetime = Random.Range(1500,2500);
            call.dir = this.ownerActor.dir;
            call.TargetPos = new Vector3(0,0,0);
            call.TargetPos += this.ownerActor.transform.position;
            
            if(this.ownerActor.target!=null){
                
                Actor targetActor = this.ownerActor.target.GetComponent<Actor>();

                if(targetActor.TargetPoint!=null){
                    call.TargetPos = targetActor.TargetPoint.transform.position;
                    call.TargetPos += new Vector3(Random.Range(-10f,10f),Random.Range(-10f,10f),0);
                }
                else{
                    call.TargetPos = this.ownerActor.target.transform.position;
                    call.TargetPos += new Vector3(0,32,0);
                }


            }
            else{
                call.TargetPos += new Vector3(300*call.dir,32,0);
            }
            
            call.deal = this.MakeDeal();

            
            if(activeSpec.condition!=null){
                for(int x=0;x<activeSpec.condition.Length;x++){
                    call.Condition = activeSpec.condition[x];
                }
            }


            call.Init();
            
            this.ownerActor.PlayBulletShell();
        }


    }

}
