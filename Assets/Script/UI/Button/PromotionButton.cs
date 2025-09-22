using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PromotionButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public int itemNo = 0;
    
    [SerializeField]
    private ItemPopup popup;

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

            if(item.promotion==-1){
                Global.controller.SmallNotice("not_enough_item");
            }
            if(Global.data.item[this.itemNo].count<=4){
                confirm=false;
                Global.controller.SmallNotice("not_enough_item");
            }

            if(confirm){
                Global.data.item[this.itemNo].count-=4;
                
                Global.data.item[item.promotion].count+=1;
                Global.data.QuestCheckByNo(10);
                popup.Refresh();


                string name = Str.LocalizedStr("ItemName",DB_Item.Entity(item.promotion).name);
                Global.controller.SmallNotice("get_item",new[] {new{name=name}});
                
                Global.soundManager.Play("ClickSuccess");
            }
            else{
                Global.soundManager.Play("ClickFailed");
            }
        }
    }

    public override void ExecuteEnd(){
        Global.data.SaveDicAdd("item",true);
        Global.controller.RefreshRecommendEquip();
    }
}
