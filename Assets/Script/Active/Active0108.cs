using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0108 : Active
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
                if(activeSpec.condition!=null){
                    for(int x=0;x<activeSpec.condition.Length;x++){
                        GameObject condition = DB_Condition.Entity(activeSpec.condition[x].no).prefab;
                        var c = Instantiate(condition, Vector3.zero, Quaternion.identity);

                        c.transform.parent = other.gameObject.transform;
                        c.transform.localScale = new Vector3(1, 1, 1);
                        c.transform.localPosition = new Vector3(0,0,0);

                        c.GetComponent<Condition>().level = Mathf.FloorToInt(activeSpec.condition[x].level);
                        c.GetComponent<Condition>().lifeTime = activeSpec.condition[x].lifeTime;
                    }
                }
            }
            
        }
        
    }
}
