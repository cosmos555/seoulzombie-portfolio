using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkinEquipButton : ButtonAnimation
{
    public GameObject quitButton;
    public int skinNo = 0;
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
        Global.player.SetEquipSkin(this.skinNo,!equip);

        this.quitButton.GetComponent<QuitPopupButton>().Execute();
        
    }

    public override void ExecuteEnd(){
        Global.data.SaveDicAdd("equipSkin");
        Global.data.CalcAddedStat();
    }
}
