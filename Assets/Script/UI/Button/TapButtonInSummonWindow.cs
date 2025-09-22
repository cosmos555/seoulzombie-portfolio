using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TapButtonInSummonWindow : ButtonAnimation
{
    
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
        if(this.window.Tap == this.type){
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
        if(this.window.summoning) return;
        if(this.type == "pickup"){
            int daily = Global.data.Daily();
            bool confirm = false;
            for(int i=0;i<Global.data.pickup.Length;i++){
                if(Global.data.pickup[i].startDate<=daily && Global.data.pickup[i].endDate>=daily){
                    this.window.SetPickup(Global.data.pickup[i]);
                    confirm = true;
                    break;
                }
            }
            if(!confirm){
                Global.controller.SmallNotice("no_pickup");
                return;
            }
        }
        this.window.Tap=this.type;
        foreach(Transform child in this.transform.parent){
            if(child.tag == "TapButton")
                child.GetComponent<TapButtonInSummonWindow>().Animation(false);
        }

    }
}