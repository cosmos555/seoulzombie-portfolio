using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CollectionButton : ButtonAnimation
{
    [SerializeField]
    private int collectionNo;
    public int CollectionNo{
        get{return collectionNo;}
        set{collectionNo = value;}
    }

    [SerializeField]
    private Image image;

    [SerializeField]
    private Ricimi.Gradient gradient;

    private bool isOn = false;

    private CollectionRow row;
    
    private void Start()
    {
        base.Start();
        row = GetComponentInParent<CollectionRow>();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public void SetColor(bool isOn){
        if(isOn == this.isOn) return;
        if(isOn){
            gradient.Color1 = new Color32(3,189,91,255);
            gradient.Color2 = new Color32(66,142,235,255);
            image.enabled = false;
            image.enabled = true;
        }
        else{
            gradient.Color1 = new Color32(3,189,91,0);
            gradient.Color2 = new Color32(66,142,235,165);
            image.enabled = false;
            image.enabled = true;
        }
        this.isOn = isOn;
    }

    public override void Execute()
    {
        if(Global.data.collection[collectionNo].isComplete){
            return;
        }

        bool confirm = true;

        foreach(StuffButton stuffButton in row.CollectionStuff){
            if(stuffButton.stuff.count-1 < stuffButton.MaxCount){
                confirm = false;
                break;
            }
        }

        if(confirm){
            
            Global.soundManager.Play("ClickSuccess");
            row.Reset();
            Global.data.collection[collectionNo].isComplete = true;

            if(row.Collection.type == "skin"){
                foreach(StuffButton stuffButton in row.CollectionStuff){
                    Global.data.item[stuffButton.stuff.value].count -= stuffButton.MaxCount;
                }
                List<Stuff> list = new List<Stuff>();

                if(row.Collection.rewardStuff != null){
                    RewardStuff rewardList = row.Collection.rewardStuff as RewardStuff;

                    foreach(var reward in rewardList.list){
                       if(reward.type == "skin")
                       {
                            Global.data.PlayerGetSkin(reward.value,(int)reward.count);
                       }
                       
                        
                        Stuff stuff = reward;
                        list.Add(stuff);
                    }

                    
                }

                
                GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
                popup.GetComponent<LightRewardPopup>().Rewards = list;

                Global.data.SaveDicAdd("item");
                Global.data.SaveDicAdd("collection");
                Global.data.SaveDicAdd("skin",true);
            }
        }

        
    }

    public override void ExecuteEnd(){
        
    }
}
