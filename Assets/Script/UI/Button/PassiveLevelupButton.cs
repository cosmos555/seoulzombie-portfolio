using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PassiveLevelupButton : ButtonAnimation
{
    public int passiveNo = 0;
    
    [SerializeField]
    private PassivePopup popup;

    private bool changed = false;

    private void Start(){
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        var passive = DB_Passive.Entity(this.passiveNo);
        if(passive != null){
            bool confirm = true;

            if(passive.before != null) {
                confirm = false;
                foreach(var before in passive.before){
                    if(Global.data.passive[before].level>0)
                        confirm=true;
                }
            }
            if(!confirm){
                Global.controller.SmallNotice("not_before_learned");
            }

            if(Global.data.wealth.sp<(passive.y+1)){
                confirm=false;
                Global.controller.SmallNotice("not_enough_pp");
            }
            if(passive.maxLevel<=Global.data.passive[this.passiveNo].level){
                confirm=false;
                Global.controller.SmallNotice("max_level");
            }
            if(Global.data.level < (passive.y+1)*passive.y*5)
            {
                confirm=false;
                Global.controller.SmallNotice("not_enough_level");
            }

            if(confirm){
                Global.data.passive[this.passiveNo].level += 1;

                popup.Upgrade();
                this.changed = true;
                Global.soundManager.Play("ClickSuccess");
                Global.data.PlayerSP();
            }
            else{
                Global.soundManager.Play("ClickFailed");
            }
        }
    }

    public override void ExecuteEnd(){
        if(this.changed){
            Global.data.CalcAddedStat();
            Global.data.SaveDicAdd("passive",true);
            popup.Emphasis();
            this.changed = false;
        }
        
    }
}
