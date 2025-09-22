using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemEquipButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public GameObject quitButton;
    public int itemNo = 0;
    public bool equip = true;
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        Global.player.SetEquip(this.itemNo,!equip);
        Global.controller.RefreshQuickslot();


        this.quitButton.GetComponent<QuitPopupButton>().Execute();
    }

    public override void ExecuteEnd(){
        Global.data.SaveDicAdd("equip");
        Global.data.SaveDicAdd("shop");
        Global.data.CalcAddedStat();
        
    }
}
