using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoButton : ButtonAnimation
{
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {
        Global.controller.SetPlayerAuto(this.toggleStatus);
    }
}
