using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class StatUpgradeRow : MonoBehaviour
{
    public Text statText;
    public LocalizeStringEvent statName;
    public LocalizeStringEvent explainText;
    public Text priceText;
    public GameObject icon;
    public int iconNo;
    public Sprite[] icons;
    public string type;
    [SerializeField]
    private RadioGroupScript radioGroup;
    [SerializeField]
    private StatUpButton button;

    [SerializeField]
    private Text statLevel;

    [SerializeField]
    private int level = 0;
    [SerializeField]
    private GameObject cover;
    [SerializeField]
    private Text levelText;

    private Player scriptPlayer;
    private int mul = 1;
    void Start()
    {
        this.icon.GetComponent<Image>().sprite = icons[this.iconNo];


        explainText.StringReference.Arguments = new[]{new {value=Calc._rStat(type)}};
        explainText.StringReference.SetReference("UI_String", "upgrade_"+type+"_1");
        explainText.RefreshString();

        statName.StringReference.SetReference("UI_String", type);
        statName.RefreshString();

        button.stat = type;

        levelText.text = "Lv."+level;
    }

    // Update is called once per frame
    void OnGUI()
    {

        if(scriptPlayer == null) scriptPlayer = Global.player;

        if(cover.activeSelf){
            if(Global.data.level >= level){
                cover.SetActive(false);
            }
        }

        if(radioGroup != null) {
            if(mul != radioGroup.Val)
            {
                mul = radioGroup.Val;
                explainText.StringReference.Arguments = new[]{new {value=Calc._rStat(type)*mul}};
                explainText.StringReference.SetReference("UI_String", "upgrade_"+type+"_1");
                explainText.RefreshString();

                statName.StringReference.SetReference("UI_String", type);
                statName.RefreshString();
            }
        }
        if(button != null) button.Mul = mul;

        this.UpdateText();
    }

    void UpdateText(){
        switch(type){
            case "att":
                priceText.text = Calc.NumberStr(Calc.PriceAtt(Global.data.stat,mul));
                long addedAtt = 0;
                if(scriptPlayer.attackType<=2)
                    addedAtt = Calc.ResultStat(scriptPlayer.rStat,"closeAtt");
                else
                    addedAtt = Calc.ResultStat(scriptPlayer.rStat,"rangeAtt");
                long att = Calc.ResultStat(scriptPlayer.rStat,"att") + addedAtt;
                statText.text = "<color=yellow>"+att.ToString("#,#0")+"</color><color=grey>(";
                statText.text += scriptPlayer.rStat.att;
                if(scriptPlayer.rStat.attInc!=0)
                    statText.text += "+"+(scriptPlayer.rStat.attInc*100).ToString("F2")+"%";
                statText.text += ")</color>";
                statLevel.text = "LV "+(Global.data.stat.att - Calc.datt)/Calc._ratt;
            break;
            case "mhp":
                priceText.text = Calc.NumberStr(Calc.PriceMhp(Global.data.stat,mul));
                statText.text = "<color=yellow>"+Calc.ResultStat(scriptPlayer.rStat,"mhp").ToString("#,#0")+"</color><color=grey>(";
                statText.text += scriptPlayer.rStat.mhp.ToString("#,#0");
                if(scriptPlayer.rStat.mhpInc!=0)
                    statText.text += "+"+(scriptPlayer.rStat.mhpInc*100).ToString("F2")+"%";
                statText.text += ")</color>";
                statLevel.text = "LV "+(Global.data.stat.mhp - Calc.dmhp)/Calc._rmhp;
            break;
            case "msp":
                priceText.text = Calc.NumberStr(Calc.PriceMsp(Global.data.stat,mul));
                statText.text = "<color=yellow>"+scriptPlayer.rStat.msp.ToString("#,#0")+"</color>";
                statLevel.text = "LV "+(Global.data.stat.msp - Calc.dmsp)/Calc._rmsp;
            break;
            case "rhp":
                priceText.text = Calc.NumberStr(Calc.PriceRhp(Global.data.stat,mul));
                statText.text = "<color=yellow>"+scriptPlayer.rStat.rhp.ToString("#,#0")+"</color>";
                statLevel.text = "LV "+(Global.data.stat.rhp - Calc.drhp)/Calc._rrhp;
            break;
            case "sat":
                priceText.text = Calc.NumberStr(Calc.PriceSat(Global.data.stat,mul));
                statText.text = "<color=yellow>"+Calc.ResultStat(scriptPlayer.rStat,"sat").ToString("#,#0")+"</color><color=grey>(";
                statText.text += scriptPlayer.rStat.sat.ToString("#,#0");
                if(scriptPlayer.rStat.satInc!=0)
                    statText.text += "+"+(scriptPlayer.rStat.satInc*100).ToString("F2")+"%";
                statText.text += ")</color>";
                statLevel.text = "LV "+(Global.data.stat.sat - Calc.dsat)/Calc._rsat;
            break;
            case "cat":
                priceText.text = Calc.NumberStr(Calc.PriceCat(Global.data.stat,mul));
                statText.text = "<color=yellow>"+Calc.ResultStat(scriptPlayer.rStat,"cat").ToString("#,#0")+"</color><color=grey>(";
                statText.text += scriptPlayer.rStat.cat.ToString("#,#0");
                if(scriptPlayer.rStat.catInc!=0)
                    statText.text += "+"+(scriptPlayer.rStat.catInc*100).ToString("F2")+"%";
                statText.text += ")</color>\n";
                statText.text += "<color=#00ff00>"+(scriptPlayer.rStat.criticalRate*100).ToString("F2")+"%</color>";
                statLevel.text = "LV "+(Global.data.stat.cat - Calc.dcat)/Calc._rcat;
            break;
            case "def":
                priceText.text = Calc.NumberStr(Calc.PriceDef(Global.data.stat,mul));
                statText.text = "<color=yellow>"+Calc.ResultStat(scriptPlayer.rStat,"def").ToString("#,#0")+"</color><color=grey>(";
                statText.text += scriptPlayer.rStat.def.ToString("#,#0");
                if(scriptPlayer.rStat.defInc!=0)
                    statText.text += "+"+(scriptPlayer.rStat.defInc*100).ToString("F2")+"%";
                statText.text += ")</color>";
                statLevel.text = "LV "+(Global.data.stat.def - Calc.ddef)/Calc._rdef;
            break;
        }
    }
}
