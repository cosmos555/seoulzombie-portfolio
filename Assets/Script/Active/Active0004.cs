using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0004 : Active
{
    [SerializeField]
    private GameObject condition;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        var c = Instantiate(condition, Vector3.zero, Quaternion.identity);

        c.transform.parent = this.ownerActor.transform;
        c.transform.localScale = new Vector3(1, 1, 90);
        c.transform.localPosition = new Vector3(0,0,-1);

        c.GetComponent<Condition>().level = Mathf.FloorToInt(activeSpec.condition[0].level);
        c.GetComponent<Condition>().lifeTime = activeSpec.condition[0].lifeTime;
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
