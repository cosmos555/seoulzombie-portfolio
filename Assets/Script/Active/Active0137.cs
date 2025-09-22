using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0137 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        this.ownerActor.sp += Mathf.FloorToInt(this.activeSpec.count);

        this.ownerActor.DmgText(-Mathf.FloorToInt(this.activeSpec.count),false);
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
