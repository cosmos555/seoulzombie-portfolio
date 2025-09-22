using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SummonTypeButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 

    [SerializeField]
    private string type;
    [SerializeField]
    private SummonWindow window;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        if(this.window.summonType == this.type){
            this.buttonSize = 0.95f;
            SetColorOn(false);
        }
        else {
            this.buttonSize = 1.0f;
            SetColorOn(true);
        }
    }

    public override void Execute()
    {
        this.window.summonType=this.type;
        this.window.fitGauge.Type = this.type+"_summon_exp";
    }
}
