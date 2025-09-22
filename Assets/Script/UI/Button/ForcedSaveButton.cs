using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ForcedSaveButton : ButtonAnimation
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
        
    }

    public override void ExecuteEnd(){
        
        Global.controller.LoadWindow.Appear();
        Global.data.SaveDicAddAll(true,()=>{
            Global.controller.LoadWindow.Disappear();
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        });
    }
}
