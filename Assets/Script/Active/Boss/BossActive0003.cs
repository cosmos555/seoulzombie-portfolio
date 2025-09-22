using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossActive0003 : Active
{
    [SerializeField]
    private GameObject minion;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        int ownerLevel = this.ownerActor.GetComponent<Monster>().Level;
        
        for(int i=0;i<activeSpec.count;i++){
            Vector3 pos = new Vector3(Random.Range(-100f,100f),Random.Range(-100f,100f),0f);
            var b = Instantiate(this.minion, this.ownerActor.transform.position+pos, Quaternion.identity);
            Monster call = b.GetComponent<Monster>();
            call.Level = ownerLevel;
            call.attack = true;
            call.PreStat = true;
            call.stat.att = this.ownerActor.stat.att;
            call.stat.sat = this.ownerActor.stat.sat;
            call.stat.mhp = this.ownerActor.stat.mhp;
            call.stat.def = 0;
            call.stat.defRate = 0.9f;

            Global.poolManager.GetObject("SummonEffectEvil",b.transform.position).GetComponent<effect>().Init();
        }
        
        this.end();
    }

    // Update is called once per frame
    void Update()
    {
        
        base.Update();

        
        
    }

    
}
