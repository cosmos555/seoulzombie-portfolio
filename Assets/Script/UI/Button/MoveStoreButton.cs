using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveStoreButton : ButtonAnimation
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
        Application.OpenURL(Global.storeURL);
        Application.Quit();
    }
}