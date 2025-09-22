using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossActive0001 : Active
{
    [SerializeField]
    private GameObject projectile;
    
    private int count=0;
    private float term=0;
    private float lastTime=0;
    private int dir=0;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
      
        this.term = this.lifeTime/Mathf.FloorToInt(this.activeSpec.count);
        this.lastTime = Time.time * 1000;
        this.dir = this.ownerActor.dir;
        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        
        float now = Time.time * 1000;

        if(now - this.lastTime > this.term){
            
            this.count++;
            Vector3 pos = this.transform.position;
            pos.x += 50*this.count * this.dir;
            var b = Instantiate(this.projectile, pos, Quaternion.identity);

            Projectile call = b.GetComponent<Projectile>();
            call.dir = this.dir;

            call.Owner = this.ownerActor;

            call.deal = this.MakeDeal();

            this.lastTime = now;

        }

        
        
    }

    
}
