using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ActiveEquipButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public GameObject popup;
    public int activeNo = 0;
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {

    
        GameObject p = Instantiate(this.popup, new Vector3(0f,0f,0f), Quaternion.identity, Global.controller.transform);
        p.GetComponent<QuickSelectPopup>().activeNo = activeNo;
        
    }

    public override void ExecuteEnd(){
        
    }
}
