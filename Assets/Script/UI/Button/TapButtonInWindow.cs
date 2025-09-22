using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings; 

public class TapButtonInWindow : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 

    [SerializeField]
    private string type;
    public string Type{
        get{
            return type;
        }
        set{
            type = value;
        }
    }
    [SerializeField]
    private Window window;
    public Window Window{
        get{
            return window;
        }
        set{
            window = value;
        }
    }
    [SerializeField]
    private LocalizeStringEvent text;
    public LocalizeStringEvent Text{
        get{
            return text;
        }
        set{
            text = value;
        }
    }

    [SerializeField]
    private GameObject bulb;


    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        if(this.window.Tap == this.type){
            this.buttonSize = 0.95f;
            SetColorOn(false);
        }
        else {
            this.buttonSize = 1.0f;
            SetColorOn(true);
        }
    }

    public void SetBulb(bool on){
        if(this.bulb!=null){
            if(this.bulb.activeSelf != on)
                this.bulb.SetActive(on);
        }
            
    }

    public override void Execute()
    {
        this.window.Tap=this.type;
        foreach(Transform child in this.transform.parent){
            if(child.tag == "TapButton")
                child.GetComponent<TapButtonInWindow>().Animation(false);
        }

    }
}
