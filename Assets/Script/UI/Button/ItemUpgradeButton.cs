using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemUpgradeButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public int itemNo = 0;
    
    [SerializeField]
    private ItemPopup popup;

    private bool changed = false;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        var item = DB_Item.Entity(this.itemNo);
        if(item != null){
            bool confirm=true;

            if(item.type=="weapon"){
                if(Global.data.wealth.part_weapon<popup.parts){
                    confirm=false;
                    Global.controller.SmallNotice("not_enough_part_weapon");
                }
            }
            else{
                if(Global.data.wealth.part_cloth<popup.parts){
                    confirm=false;
                    Global.controller.SmallNotice("not_enough_part_cloth");
                }
            }
            if(Global.data.wealth.gold<popup.gold){
                confirm=false;
                Global.controller.SmallNotice("not_enough_gold");
            }

            if(confirm){
                Global.data.item[this.itemNo].upgrade+=1;
                if(item.type=="weapon") {
                    Global.data.PlayerGetWealth(4,-popup.parts);
                }
                else {
                    Global.data.PlayerGetWealth(5,-popup.parts);
                }
                Global.data.PlayerGetWealth(1,-popup.gold);
                Global.data.PlayerGetWealth(29,1);

                if(item.type=="weapon") Global.data.PlayerGetWealth(30,item.grade);
                else if(item.type=="hat") Global.data.PlayerGetWealth(31,item.grade);
                else if(item.type=="top") Global.data.PlayerGetWealth(32,item.grade);
                else if(item.type=="bottom") Global.data.PlayerGetWealth(33,item.grade);
                else if(item.type=="shoes") Global.data.PlayerGetWealth(34,item.grade);
                Global.data.QuestCheckByNo(3);
                popup.Upgrade();
                this.changed = true;
                Global.soundManager.Play("ClickSuccess");
            }
            else{
                Global.soundManager.Play("ClickFailed");
            }
        }

    }

    public override void ExecuteEnd(){
        if(this.changed){
            Global.data.SaveDicAdd("item");
            Global.data.SaveDicAdd("wealth");
            Global.data.CalcAddedStat();
            popup.Emphasis();
            this.changed = false;
        }
        
    }
}
