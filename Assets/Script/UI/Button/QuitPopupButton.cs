using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuitPopupButton : ButtonAnimation
{
    [SerializeField]
    private GameObject popup;
    [SerializeField]
    private string popupType;
    

    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        //     case "item":
        //     case "active":
        //     case "quickselect":
        //     case "getitem":
        //     case "clearing":
        //     case "clearingresult":

        //     case "clearingresult":
        this.popup.GetComponent<Popup>().Quit();
    }
}
