using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class QuickSlotDelete : ButtonAnimation
{
    [SerializeField]
    private int no;
    
    private float rate = 0f;

    [SerializeField]
    private QuickSlotButton quickSlotButton;


    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
        
    }

    public int DataNo(){
        return (quickSlotButton.Preset*Calc.QuickslotMax) + no;
    }

    public override void Execute()
    {
        if(Global.data.quickslot[this.DataNo()].value!=-1){
            ActiveDC activeDC = Global.player.active[Global.data.quickslot[this.DataNo()].value];

            if(activeDC.remainCoolTime>0){
                Global.controller.SmallNotice("deny_from_cooltime");
                return;
            }
        }
        
        Global.data.quickslot[this.DataNo()].value = -1;
        if(quickSlotButton!=null) quickSlotButton.Refresh = true;
        Global.controller.SetQuickslotAuto(no,false,quickSlotButton.Preset);
        Global.data.SaveDicAdd("quickslot");
    }
}
