using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class RollDiceButton : ButtonAnimation
{
    public int price = 10;
    
    [SerializeField]
    private DiceStat diceStat;

    [SerializeField]
    private TMPro.TextMeshProUGUI priceText;
   
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        
        int wealth = Global.data.wealth.dice;
        if(wealth>=price){
            if(diceStat.ConfirmMax()){
                Global.controller.Confirm("its_max_stat").Callback = ()=>{
                    if(diceStat.RollDice()){
                        Global.data.PlayerGetWealth(11,-price);
                        
                        
                        Global.soundManager.Play("ClickSpecial");
                    }
                    else
                    {
                        Global.controller.SmallNotice("not_available_change_option");
                        Global.soundManager.Play("ClickFailed");
                    }
                };
            }
            else{
                if(diceStat.RollDice()){
                    Global.data.PlayerGetWealth(11,-price);
                    
                    Global.soundManager.Play("ClickSpecial");
                }
                else
                {
                    Global.controller.SmallNotice("not_available_change_option");
                    Global.soundManager.Play("ClickFailed");
                }
            }
            
        }
        else{
            Global.controller.SmallNotice("not_enough_dice");
            Global.soundManager.Play("ClickFailed");
        }
        
        
    }

    public override void ExecuteEnd(){
        Global.data.CalcAddedStat();
        this.Save();
    }
}
