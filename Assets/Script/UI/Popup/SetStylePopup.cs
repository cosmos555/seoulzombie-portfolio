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

public class SetStylePopup : Window
{
    [SerializeField]
    private LocalizeStringEvent message;

    [SerializeField]
    private Dropdown subtype;
    // Start is called before the first frame update
    void Start()
    {

    
    }

   
    
    // Update is called once per frame
    void OnGUI()
    {       

    }

    public void Confirm(){
        if(this.tap!=""){
            List<Stuff> list = new List<Stuff>();

            Stuff stuff = new Stuff();   

            if(this.tap=="soldier"){
                stuff.type = "item";
                stuff.value = 172;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.item[172].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 21;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[21].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 19;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[19].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 36;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[36].count=1;

                this.subtype.value = 1;
            }
            else if(this.tap=="psychic"){
                stuff.type = "item";
                stuff.value = 144;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.item[144].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 39;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[39].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 38;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[38].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 44;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[44].count=1;

                this.subtype.value = 2;
            }
            else if(this.tap=="combat"){
                stuff.type = "item";
                stuff.value = 116;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.item[116].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 6;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[6].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 42;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[42].count=1;

                stuff = new Stuff();   
                stuff.type = "active";
                stuff.value = 46;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.active[46].count=1;

                this.subtype.value = 3;
            }

            stuff = new Stuff();   
            stuff.type = "item";
            stuff.value = 4;
            stuff.count = 1;
            list.Add(stuff);
            Global.data.item[4].count=1;
            stuff = new Stuff();   
            stuff.type = "item";
            stuff.value = 32;
            stuff.count = 1;
            list.Add(stuff);
            Global.data.item[32].count=1;
            stuff = new Stuff();   
            stuff.type = "item";
            stuff.value = 60;
            stuff.count = 1;
            list.Add(stuff);
            Global.data.item[60].count=1;
            stuff = new Stuff();   
            stuff.type = "item";
            stuff.value = 88;
            stuff.count = 1;
            list.Add(stuff);
            Global.data.item[88].count=1;


            Global.data.SaveDicAdd("item");
            Global.data.SaveDicAdd("active",true);

            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
            popup.GetComponent<LightRewardPopup>().Rewards = list;
            
            Global.soundManager.Play("ClickSpecial");


            this.gameObject.SetActive(false);
        }
        else{
            message.StringReference.SetReference("UI_String", "need_choose_style");
            message.RefreshString();
            message.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.5f,10,1);
        }
    }

    protected override void TapRefresh(){
        
           

        message.StringReference.Arguments = new[]{new {value = Str.LocalizedStr("UI_String", this.tap)}};
        message.StringReference.SetReference("UI_String", "choose_style");
        message.RefreshString();
        message.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.5f,10,1);
    }
    
}
