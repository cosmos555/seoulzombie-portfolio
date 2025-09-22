using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BossSummonButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 

    public GameObject monsterCounter;
    
    private bool pushed = false;
    private float bounceTime = 0f;
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        if(!this.pushed) {
            float now = Time.time * 1000;
            if(now - this.bounceTime >= 1000) {
                transform.localScale = new Vector3(1.1f,1.1f,1.1f);
                this.bounceTime = now;
            } else {
                float prog = (now - this.bounceTime) / 1000;

                prog = EasingFunctions.callName("easeOutElastic",1.1f,1.0f,prog);

                transform.localScale = new Vector3(prog,prog,prog);
            }
        }
    }

    public override void Execute()
    {
        this.pushed = true;
        this.monsterCounter.GetComponent<MonsterCounter>().SummonBoss();
    }
}
