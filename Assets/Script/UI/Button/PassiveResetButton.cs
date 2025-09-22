using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class PassiveResetButton : ButtonAnimation
{
    [SerializeField]
    private int price = 1000;

    [SerializeField]
    private SkillWindow skillWindow;

    [SerializeField]
    private TMPro.TextMeshProUGUI resetPrice;

    private void Start(){
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        int p = (Global.data.level - Global.data.wealth.sp) * 1000;
        if(price != p){
            price = p;
            resetPrice.text = "<sprite=3> - "+price.ToString("#,#0");
        }
    }

    public override void Execute()
    {
        if(price>0){
             if(Global.data.wealth.gold<price){
                Global.controller.SmallNotice("not_enough_gold");
                Global.soundManager.Play("ClickFailed");
                return;
            }

            Global.data.PlayerGetWealth(1,-price);
            foreach(var p in Global.data.passive){
                p.level = 0;
            }
            Global.soundManager.Play("ClickSuccess");
            Global.data.PlayerSP();
        }
        else{
            Global.controller.SmallNotice("thereisnoreset");
            Global.soundManager.Play("ClickFailed");
        }
       
    }

    public override void ExecuteEnd(){
        skillWindow.RefreshAll("passive");
        Global.data.CalcAddedStat();
        Global.data.SaveDicAdd("wealth");
        Global.data.SaveDicAdd("passive",true);
    }
}
