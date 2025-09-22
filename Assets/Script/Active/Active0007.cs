using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Active0007 : Active
{
    [SerializeField]
    private GameObject minion;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        Vector3 pos = new Vector3(Random.Range(-100f,100f),Random.Range(-100f,100f),0f);
        var b = Instantiate(this.minion, this.ownerActor.transform.position+pos, Quaternion.identity);
        Minion call = b.GetComponent<Minion>();
        float moveSpeed = call.stat.moveSpeed;

        Deal deal = this.MakeDeal();
        call.stat.att = deal.sat + deal.att;
        call.stat.sat = deal.sat;
        call.stat.satInc = 0f;
        call.stat.attInc = 0f;
        call.stat.moveSpeed = moveSpeed;
        call.SetOwner(this.ownerActor.gameObject);

        Global.poolManager.GetObject("SummonEffect",b.transform.position).GetComponent<effect>().Init();

        this.end();
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
    }

    
}
