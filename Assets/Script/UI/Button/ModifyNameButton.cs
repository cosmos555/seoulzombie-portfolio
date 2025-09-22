using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ModifyNameButton : ButtonAnimation
{
    
    public SetNicknamePopup popup;
    
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        
    }

    public override void Execute()
    {
        if(Global.data.wealth.cNick<=0) return;
        popup.Appear();
    }

    public override void ExecuteEnd(){
        
    }
}
