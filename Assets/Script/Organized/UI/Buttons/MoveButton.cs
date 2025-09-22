using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveButton : ButtonAnimation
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
        Global.controller.WindowOnOff("Move Window");
    }
}
