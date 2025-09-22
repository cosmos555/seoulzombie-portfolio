using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class YesButton : ButtonAnimation
{
    [SerializeField]
    private ConfirmPopup popup;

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
