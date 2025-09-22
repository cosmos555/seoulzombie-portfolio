using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0106 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
        
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other)
        {
            string targetTag = "Monster";
            if(this.ownerActor!=null){
                if(this.ownerActor.gameObject.tag == "Monster") targetTag = "Player";
            }
            
            if (other.gameObject.tag == targetTag){
                
                var target = other.gameObject.GetComponent<Actor>();

                if(target.hp>0){
                    Vector3 dir = other.transform.position - this.ownerActor.transform.position;
                    target.Push(dir,10);
                    this.Hit(other.gameObject);
                }
                
            }
            
        }
        
    }
}
