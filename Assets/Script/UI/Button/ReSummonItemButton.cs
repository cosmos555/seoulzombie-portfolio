using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ReSummonItemButton : ButtonAnimation
{

    [SerializeField]
    private TMPro.TextMeshProUGUI text;

    [SerializeField]
    private GetItemPopup popup;
    
    private ButtonAnimation buttonAnimation; 


    private int price;
    private int count = 10;
    private void Start()
    {
        base.Start();

        
        this.SetPrice();
    }

    void SetPrice(){
        if(this.popup.summon){

            this.price = this.popup.itemSummonButton.price;

           
            if(this.popup.itemSummonButton.Token == 0){
                
                this.count = this.price/100;

                if(Global.data.wealth.item_summon_token>=100*this.count){
                    text.text = "<sprite name=item_summon_token> "+(100*this.count).ToString("#,#0");
                }
                else text.text = "<sprite name=dia> "+price.ToString("#,#0");
            }
            else if(this.popup.itemSummonButton.Token == 1){

                this.count = this.price/3000;

                if(Global.data.wealth.skill_summon_token>=100*this.count){
                    text.text = "<sprite name=skill_summon_token> "+(100*this.count).ToString("#,#0");
                }
                else text.text = "<sprite name=dia> "+price.ToString("#,#0");
            }
            else{
                text.text = "<sprite name=dia> "+price.ToString("#,#0");
            }
            

        }
    }
 
    void OnGUI(){
        base.OnGUI();

        this.SetPrice();
    }

    
    public override void Execute()
    {   

        bool confirm = false;

        if(this.popup.itemSummonButton.Token == 0){
            if(Global.data.wealth.item_summon_token>=100*this.count){
                confirm = true;
                Global.data.PlayerGetWealth(12,-100*this.count);
            }
        }
        else if(this.popup.itemSummonButton.Token == 1){
            if(Global.data.wealth.skill_summon_token>=100*this.count){
                confirm = true;
                Global.data.PlayerGetWealth(13,-100*this.count);
            }
        }

        if(!confirm){
            if(this.price<=Global.data.wealth.dia){
                confirm = true;
                Global.data.PlayerGetWealth(2,-this.price);
            }
            else {
                Global.controller.SmallNotice("not_enough_dia");
                Global.soundManager.Play("ClickFailed");
            }
        }

        if(confirm){
            this.popup.itemSummonButton.summon(this.popup);
        }

        
    }
}