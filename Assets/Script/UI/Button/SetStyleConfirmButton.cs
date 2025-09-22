using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetStyleConfirmButton : ButtonAnimation
{
    [SerializeField]
    private SetStylePopup popup;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }


    public override void Execute()
    {
        popup.Confirm();
    }
}
