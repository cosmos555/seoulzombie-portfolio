using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SummonButton : ButtonAnimation
{
    
    public int count = 1,price = 100;
    [SerializeField]
    private GameObject popup;

    [SerializeField]
    private SummonWindow window;

    [SerializeField]
    private TMPro.TextMeshProUGUI text;

    [SerializeField]
    private int token;
    public int Token{
        get{return token;}
    }

    private bool useToken = false;
    
    private ButtonAnimation buttonAnimation; 
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        
        if(this.useToken){
            if(token == 0){
                if(Global.data.wealth.item_summon_token<100*count){
                    this.useToken = false;
                    text.text = "<sprite name=dia> "+price.ToString("#,#0");
                }
            }
            else if(token == 1){
                if(Global.data.wealth.skill_summon_token<100*count){
                    this.useToken = false;
                    text.text = "<sprite name=dia> "+price.ToString("#,#0");
                }
            }
        }
        else{
            if(token == 0){
                if(Global.data.wealth.item_summon_token>=100*count){
                    this.useToken = true;
                    text.text = "<sprite name=item_summon_token> "+(100*count).ToString("#,#0");
                }
            }
            else if(token == 1){
                if(Global.data.wealth.skill_summon_token>=100*count){
                    this.useToken = true;
                    text.text = "<sprite name=skill_summon_token> "+(100*count).ToString("#,#0");
                }
            }
        }
        
        
    }

    public void summon(GetItemPopup summonPopup = null){
        string type = window.summonType;

        bool skip = false;        
        if(summonPopup==null){
            GameObject p = Instantiate(this.popup, new Vector3(0f,0f,0f), Quaternion.identity, Global.controller.transform);
            summonPopup = p.GetComponent<GetItemPopup>();
        }
        else{
            
            summonPopup.Init();
            skip = true;
        }
        
        summonPopup.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
        int wealth = (int)System.Convert.ToInt32(new Wealth().GetType().GetField(type+"_summon_exp").GetValue(Global.data.wealth));
        int level = Calc.GetSummonLevel(wealth);
        List<Stuff> list;
        if(type=="skill"){
            if(window.Tap=="pickup"){
                list = Calc.SummonActiveList(count,window.PickupDC.list);
                Global.data.PlayerGetWealth(79,count);
                for(int i=0;i<list.Count;i++){
                    if(window.PickupDC.list.Contains(list[i].value)){
                            Global.data.PlayerSetWealth(79,0);
                    }
                }
            }
            else
                list = Calc.SummonActiveList(count);
        }
        else list = Calc.SummonItemList(level,type,count);
        summonPopup.list = list;
        summonPopup.summon = true;
        summonPopup.itemSummonButton = this;
        summonPopup.Window = this.window;

        if(skip) 
            summonPopup.Skip();
        
        switch(type){
            case "weapon":            
                Global.data.PlayerGetWealth(23,count);
                Global.data.QuestCheckByNo(11,count);
                Global.data.QuestCheckByNo(14,count);
            break;
            case "hat":
                Global.data.PlayerGetWealth(24,count);
                Global.data.QuestCheckByNo(11,count);
                Global.data.QuestCheckByNo(14,count);
            break;
            case "top":
                Global.data.PlayerGetWealth(25,count);
                Global.data.QuestCheckByNo(11,count);
                Global.data.QuestCheckByNo(14,count);
            break;
            case "bottom":
                Global.data.PlayerGetWealth(26,count);
                Global.data.QuestCheckByNo(11,count);
                Global.data.QuestCheckByNo(14,count);
            break;
            case "shoes":
                Global.data.PlayerGetWealth(27,count);
                Global.data.QuestCheckByNo(11,count);
                Global.data.QuestCheckByNo(14,count);
            break;
            case "skill":
                Global.data.PlayerGetWealth(28,count);
                Global.data.QuestCheckByNo(15,count);
            break;

        }

        
        Global.data.PlayerGetStuffs(list);
        Global.data.SaveDicAdd("wealth",true);
        window.summoning = false;
        
    }
    public override void Execute()
    {
        bool confirm = false;
        if(window.summoning){
            Global.controller.SmallNotice("itssummoning");
        }
        else if(!useToken){
            if(price<=Global.data.wealth.dia){
                confirm = true;
            }
            else {
                Global.controller.SmallNotice("not_enough_dia");
                Global.soundManager.Play("ClickFailed");
            }
        }
        else {
            if(token == 0)
            {
                if(Global.data.wealth.item_summon_token>=100*count){
                    confirm = true;
                }
                else {
                    Global.controller.SmallNotice("not_enough_item_summon_token");
                    Global.soundManager.Play("ClickFailed");
                }
            }
            else if(token == 1){
                if(Global.data.wealth.skill_summon_token>=100*count){
                    confirm = true;
                }
                else {
                    Global.controller.SmallNotice("not_enough_skill_summon_token");
                    Global.soundManager.Play("ClickFailed");
                }
            }
        }

        if(window.Tap == "pickup"){
            int daily = Global.data.Daily();

            if(daily<window.PickupDC.startDate || window.PickupDC.endDate<daily){
                window.Tap = "skill";
                confirm = false;
            }
        }

        if(confirm){
        
            Global.soundManager.Play("ClickSuccess");
            string type = window.summonType;
            window.machine.start(()=>{
                
                if(!useToken){
                    Global.data.PlayerGetWealth(2,-price);
                }
                else{
                    if(token == 0){
                        Global.data.PlayerGetWealth(12,-100*count);
                    }
                    else if(token == 1){
                        Global.data.PlayerGetWealth(13,-100*count);
                    }
                }
                
                this.summon();
                
            });
            
            window.summoning = true;
            
        }
        
        
    }
}
