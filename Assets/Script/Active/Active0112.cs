using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0112 : Active
{
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        Deal deal = this.MakeDeal();
        
        deal.sat *= -1;
        deal.criticalRate = 0f;
        this.ownerActor.hit(deal);

    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
