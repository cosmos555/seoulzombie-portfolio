using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;

public class FitGauge : MonoBehaviour
{
    [SerializeField]
    private RectTransform bar;
    [SerializeField]
    private Text level,rate,stat;
    [SerializeField]
    private LocalizeStringEvent name;
    [SerializeField]
    private string type;
    public string Type{
        set{
            type = value;
            Set();
        }
    }

    private long value = 0l;
    private long _value = -1l;

    private bool inAnimate = false;

    [SerializeField]
    private bool percent = false;

    [SerializeField]
    private RectTransform _rect;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Set(){
        var rate = 0f;
        float maxWidth = this._rect.rect.width;

        this.name.StringReference.SetReference("UI_String", type+"_level");
        this.name.RefreshString();


        if(value!=_value){
            long dist = value-_value;
            if(dist/10 != 0) dist = dist/10;
            _value += dist;
        

            int level = 0;
            long lexp = 0;
            long mexp = 0;
            int maxLevel = 0;

            switch(this.type){
                case "all_upgrade":
                case "weapon_upgrade":
                case "hat_upgrade":
                case "top_upgrade":
                case "bottom_upgrade":
                case "shoes_upgrade":
                    level = Calc.GetUpgradeLevel(Mathf.RoundToInt(_value));
                    lexp = (int)Calc.GetUpgradeExp(level);
                    mexp = (int)Calc.GetUpgradeExp(level+1);
                break;
                case "player":
                    level = Global.info.GetLevel(_value);
                    lexp = Global.info.GetExp(level);
                    mexp = Global.info.GetExp(level+1);
                break;
                case "weapon_summon_exp":case "hat_summon_exp":case "top_summon_exp":case "bottom_summon_exp":case "shoes_summon_exp": case "skill_summon_exp":
                    level = Calc.GetSummonLevel((int)_value);
                    lexp = Calc.GetSummonExp(level);
                    mexp = Calc.GetSummonExp(level+1);
                    maxLevel = 5;
                break;

            }

            rate = 1-(float)(_value-lexp)/(float)(mexp-lexp);

            if(maxLevel>0 && level>=maxLevel) {
                rate = 0f;
                this.level.text = "LEVEL MAX";
                this.rate.text = "";
            }
            else{
                this.level.text = "LEVEL "+level;
                this.rate.text = (_value-lexp).ToString("#,#0")+"/"+(mexp-lexp).ToString("#,#0");
                if(percent) this.rate.text += "(" + ((1f-rate)*100f).ToString("F2") + "%)";
            }
            
        
            bar.offsetMax = new Vector2(-maxWidth*rate,0);
            
            
            bool viewStat = true;
            string statName = "";
            float statValue = (level-1)*0.01f;
            switch(this.type){
                case "all_upgrade":
                    statName = "expInc";
                break;
                case "weapon_upgrade":
                    statName = "attInc";
                break;
                case "hat_upgrade":
                    statName = "satInc";
                break;
                case "top_upgrade":
                    statName = "defInc";
                break;
                case "bottom_upgrade":
                    statName = "mhpInc";
                break;
                case "shoes_upgrade":
                    statName = "catInc";
                break;
                default: viewStat = false;
                break;
            }
            if(viewStat){
                this.stat.gameObject.SetActive(true);
                this.stat.text = Str.LocalizedStr("UI_String",statName)+" <color=blue>+"+Calc.StatToString(statValue,statName)+"</color>";
            }
            else{
                this.stat.gameObject.SetActive(false);
            }
        }

    }
    // Update is called once per frame
    void OnGUI()
    {
        this.SetValue();
    }

    void Reaction(){
        if(!inAnimate){
            inAnimate = true;

            this.transform.DOScale(0.9f,0f).OnComplete(()=>{
                this.transform.DOScale(1f,0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    inAnimate = false;
                });
            });
        }
    }

    public void ForcedReset(){
        _value = -1l;
    }

    void SetValue(){
        
        long nValue = 0l;
        switch(type){
            case "player":
                nValue = Calc.exp(Global.data.stat);
            break;
            default:
                nValue = (int)System.Convert.ToInt32(new Wealth().GetType().GetField(type).GetValue(Global.data.wealth));
            break;
        }

        if(this.value!=nValue){
            this.value = nValue;
            this.Reaction();
        }

        Set();
    }
}
