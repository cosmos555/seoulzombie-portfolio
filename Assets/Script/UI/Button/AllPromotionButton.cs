using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AllPromotionButton : ButtonAnimation
{
    
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        List<Stuff> list = new List<Stuff>();


        for(int i=0;i<Global.data.item.Count;i++){
            if(Global.data.item[i].count>4){

                
                var item = DB_Item.Entity(i);
                if(item!=null){
                    if(item.promotion != -1){
                        Global.soundManager.Play("ClickSuccess");
                        int count = Global.data.item[i].count-1;
                        count = count/4;
                        Global.data.item[item.promotion].count += count;
                        Global.data.item[i].count -= (count*4);
                        Global.data.QuestCheckByNo(10);

                        bool isList = false;
                        if(Global.data.item[item.promotion].count<4){
                            isList=true;
                        }
                        else{
                            if(DB_Item.Entity(item.promotion).promotion == -1){
                                isList=true;
                            }
                        }

                        if(isList){
                            Stuff stuff = new Stuff();
                            stuff.type = "item";
                            stuff.value = item.promotion;
                            stuff.count = count;
                            list.Add(stuff);
                        }
                    }
                }
            }
        }
        
        Global.data.SaveDicAdd("item",true);
        
        if(list.Count>0){
            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
            popup.GetComponent<LightRewardPopup>().Rewards = list;
        }
    }

    public override void ExecuteEnd(){
        Global.controller.RefreshRecommendEquip();
    }
}
