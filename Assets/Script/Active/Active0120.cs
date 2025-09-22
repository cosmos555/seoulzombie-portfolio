using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0120 : Active
{
    [SerializeField]
    private GameObject projectile;
    // Start is called before the first frame update

    private float projectileTerm = 250f;
    private float projectileTime = 0f;

    
    private List<Collider2D> triggerList = new List<Collider2D>();


    void Start()
    {
        base.Start();
        if(this.ownerActor.Type == "player")
        {
        
            this.ownerActor.SetStatus("attackSpeed",4f);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        base.Update();

        float now = Time.time * 1000;

        if(projectileTime + projectileTerm < now){
            
            
            Deal deal = this.MakeDeal();
            for(int i = 0; i < triggerList.Count; i++){
                    var monster = triggerList[i].gameObject.GetComponent<Actor>();
                    if(monster.hp>0){
                        
                        monster.hit(deal);
                    }
            }

            projectileTime = now;
        }

        Vector3 scale = this.transform.localScale;
        scale.x = this.ownerActor.dir;
        this.transform.localScale = scale;

    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.isTrigger)
        {
            if(this.triggerList.Contains(other))
            {
                //add the object to the list
                this.triggerList.Remove(other);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.isTrigger)
        {
            string targetTag = "Monster";
            if(this.ownerActor!=null){
                if(this.ownerActor.gameObject.tag == "Monster") targetTag = "Player";
            }
            
            if (other.gameObject.tag == targetTag){
                if(!this.triggerList.Contains(other))
                {
                    //add the object to the list
                    this.triggerList.Add(other);
                }
            }
        }
    }
}
