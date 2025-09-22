using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class AttendanceButton : ButtonAnimation
{
    [SerializeField]
    private GameObject Screen;

    [SerializeField]
    private GameObject bulb;

    [SerializeField]
    private string passName = "attendance";

    private void Start()
    {
        base.Start();

        if(Check()) Execute();
    }
 
    void OnGUI(){
        base.OnGUI();
        
        if(!this.bulb.activeSelf){
            if(Check()){
                this.bulb.SetActive(true);
            }
        }
        else{
            if(!Check()){
                this.bulb.SetActive(false);
            }
        }
    }

    bool Check(){
        int prog = Global.data.pass[passName].prog;
        if(prog>Global.data.pass[passName].check.Length)
            prog = Global.data.pass[passName].check.Length;
        
        prog -= 1;
        if(prog<0) prog = 0;
        if(Global.data.pass[passName].check[prog]<2)
            return true;
        else
            return false;

    }

    public override void Execute()
    {
        
        Screen.SetActive(true);
        
        
    }
}
