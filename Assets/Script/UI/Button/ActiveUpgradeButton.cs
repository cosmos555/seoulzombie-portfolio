using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ActiveUpgradeButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public int activeNo = 0;
    
    [SerializeField]
    private ActivePopup popup;

    private bool changed = false;

    private void Start(){
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        if(Global.data.active[this.activeNo].upgrade<120){
            var active = DB_Active.Entity(this.activeNo);
            if(active != null){
                bool confirm=true;

                if(Global.data.wealth.gold<popup.gold){
                    confirm=false;
                    Global.controller.SmallNotice("not_enough_gold");
                }
                if(Global.data.active[this.activeNo].count<=popup.maxCount){
                    confirm=false;
                    Global.controller.SmallNotice("not_enough_skill");
                }

                if(confirm){
                    Global.data.active[this.activeNo].upgrade += 1;
                    Global.data.active[this.activeNo].count -= popup.maxCount;

                    Global.data.PlayerGetWealth(1,-popup.gold);
                    Global.data.PlayerGetWealth(35,1);
                    Global.data.QuestCheckByNo(4);
                    popup.Upgrade();
                    this.changed = true;
                    Global.soundManager.Play("ClickSuccess");
                }
                else{
                    Global.soundManager.Play("ClickFailed");
                }
            }
        }
        
    }

    public override void ExecuteEnd(){
        if(this.changed){
            Global.data.SaveDicAdd("wealth",true);
            Global.data.SaveDicAdd("active",true);
            popup.Emphasis();
            this.changed = false;
        }
    }
}
