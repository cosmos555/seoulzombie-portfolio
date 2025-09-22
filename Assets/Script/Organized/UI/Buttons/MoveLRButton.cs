using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveLRButton : ButtonAnimation
{
    public string type;
    public GameObject moveWindow;
    private ButtonAnimation buttonAnimation; 
    private GameObject controller;
    private MoveWindow moveWindowScript;
    private void Start()
    {
        base.Start();
        this.moveWindowScript = moveWindow.GetComponent<MoveWindow>();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    

    public override void Execute()
    {
        if(type == "r") {
            this.moveWindowScript.groupIdx++;
        }
        else if(type == "l") {
            this.moveWindowScript.groupIdx--;
        }
    }
}
