using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PopupSkipButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    [SerializeField]
    private GameObject popup;
    public bool quit = false;
    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        this.popup.GetComponent<GetItemPopup>().Skip();

    }
}
