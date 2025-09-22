using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StatusButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    

    public override void Execute()
    {
        Global.controller.WindowOnOff("Status Window");
    }
}
