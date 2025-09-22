using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0001 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();


        if(activeSpec.condition!=null){
            for(int x=0;x<activeSpec.condition.Length;x++){
                GameObject condition = DB_Condition.Entity(activeSpec.condition[x].no).prefab;
                var c = Instantiate(condition, Vector3.zero, Quaternion.identity);

                c.transform.parent = this.ownerActor.transform;
                c.transform.localScale = new Vector3(1, 1, 1);
                c.transform.localPosition = new Vector3(0,0,-1);

                c.GetComponent<Condition>().level = Mathf.FloorToInt(activeSpec.condition[x].level);
                c.GetComponent<Condition>().lifeTime = activeSpec.condition[x].lifeTime;
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
