using System;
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


public class PassivePopup : Popup
{
    [SerializeField]
    private GameObject quitButton,image;
    [SerializeField]
    private PassiveLevelupButton levelupButton;
    public int passiveNo=0;

    [SerializeField]
    private LocalizeStringEvent name;
    
    [SerializeField]
    private LocalizeStringEvent leveluptext;
    
    [SerializeField]
    private Text levelText,cStatName,nStatName,cStat,nStat,priceText;


    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        this.Refresh();

    }

    public void Upgrade(){
        this.Emphasis();
        this.Refresh();
    }
    

    void Refresh(){
        if(Global.info != null)
        {
            var passive = DB_Passive.Entity(this.passiveNo);
            if(passive != null){
                int level = Global.data.passive[this.passiveNo].level;
                if(level>=passive.maxLevel) levelText.text = "MAX";
                else levelText.text = "LV. "+level;


                var img = this.image.GetComponent<Image>();
                img.sprite = passive.icon;

                name.StringReference.SetReference("PassiveName", passive.name);
                name.RefreshString();

                Stat stat = Calc.ConvertInfo(passive.value as StatInfo);
                var list = typeof(Stat).GetFields();
                foreach(var prop in list){
                    
                    var val = stat.GetType().GetField(prop.Name).GetValue(stat);
                    float value = (float)System.Convert.ToDouble(val);
                    

                    if(value!=0f){
                        string name = Str.LocalizedStr("UI_String", prop.Name);

                        int outI;
                        bool isFloat = false;
                        if(int.TryParse(val.ToString(),out outI))
                            isFloat = false;
                        else
                            isFloat = true;

                        
                        string v;
                        if(!isFloat)
                            v = "+"+(value*level);
                        else
                            v = "+" + ((value*level) * 100f).ToString("F2") + "%";
                        
                        cStatName.text = name;
                        cStat.text = v;

                        if(level<passive.maxLevel){
                            
                            string nV;
                            if(!isFloat)
                                nV = "+"+(value*(level+1));
                            else
                                nV = "+" + ((value*(level+1)) * 100f).ToString("F2") + "%";

                            nStatName.text = name;
                            nStat.text = nV;
                        }
                        else{
                            nStatName.text = "";
                            nStat.text = "";
                        }


                        break;
                    }
                }


                priceText.text = "PP - "+(passive.y+1);
                

                this.levelupButton.passiveNo = this.passiveNo;


                if(Global.data.passive[this.passiveNo].level==0){
                    leveluptext.StringReference.SetReference("UI_String", "learn");
                    leveluptext.RefreshString();
                }
                else{
                    leveluptext.StringReference.SetReference("UI_String", "levelup");
                    leveluptext.RefreshString();
                }


                if(Global.data.passive[this.passiveNo].level>=passive.maxLevel){
                    levelupButton.gameObject.SetActive(false);
                }
                else{
                    levelupButton.gameObject.SetActive(true);
                }
                
                
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
       
        
    }

}
