using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0129 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();


        GameObject[] list = GameObject.FindGameObjectsWithTag("Minion");
        
        foreach(GameObject candidate in list){
            Minion minion = candidate.GetComponent<Minion>();
            if(minion.Owner == this.ownerActor.gameObject && !minion.Pet){
                if(activeSpec.condition!=null){
                    for(int x=0;x<activeSpec.condition.Length;x++){
                        GameObject condition = DB_Condition.Entity(activeSpec.condition[x].no).prefab;
                        var c = Instantiate(condition, Vector3.zero, Quaternion.identity);

                        c.transform.parent = candidate.transform;
                        c.transform.localScale = new Vector3(1, 1, 1);
                        c.transform.localPosition = new Vector3(0,0,-1);

                        c.GetComponent<Condition>().level = Mathf.FloorToInt(activeSpec.condition[x].level);
                        c.GetComponent<Condition>().lifeTime = activeSpec.condition[x].lifeTime;
                    }
                }
            }
        }


    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
