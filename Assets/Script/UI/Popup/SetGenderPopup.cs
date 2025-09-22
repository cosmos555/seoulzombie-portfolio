using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;

public class SetGenderPopup : Window
{
    [SerializeField]
    private LocalizeStringEvent message;

    [SerializeField]
    private SimpleEventButton confirmButton;

    // Start is called before the first frame update
    void Start()
    {
        this.confirmButton.callback = ()=>{
            Confirm();
        };
    
    }
    
   
    // Update is called once per frame
    void OnGUI()
    {       

    }

    public void Confirm(){
        if(this.tap!=""){
            if(this.tap=="m")
                Global.data.SetGender(0);
            else if(this.tap=="w")
                Global.data.SetGender(1);
            
            Global.data.PlayerGetWealth(86,-1);
            Global.data.SaveDicAdd("wealth");
            Global.data.SaveDicAdd("equip");
            Global.data.SaveDicAdd("equipSkin",true);
            this.gameObject.SetActive(false);
        }
    }

    protected override void TapRefresh(){
        
           
        message.StringReference.SetReference("UI_String", "gender_"+this.tap);
        message.RefreshString();
        message.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.5f,10,1);
    }
    
}
