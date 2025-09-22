using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;

public class HigherEquipPopup : Popup
{

    [SerializeField]
    private int itemNo;
    public int ItemNo{
        set{
            itemNo = value;
        }
        get{
            return itemNo;
        }
    }

    [SerializeField]
    private StuffButton stuffButton;

    [SerializeField]
    private SimpleEventButton equipButton,quitButton;



    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        this.equipButton.callback = ()=>{
            Global.player.SetEquip(this.itemNo,false);
            Global.controller.RefreshQuickslot();
            Global.data.SaveDicAdd("equip");
            Global.data.CalcAddedStat();
            Quit();
        };
        this.quitButton.callback = ()=>{
            Quit();
        };

        this.stuffButton.JustView = true;
        this.stuffButton.stuff.type = "item";
        this.stuffButton.stuff.value = this.itemNo;
        this.stuffButton.stuff.count = 1;

        this.body.GetComponent<RectTransform>().DOAnchorPos(new Vector2(-20f,400f),1f).SetEase(Ease.OutBack);
    }

    void Update(){
        for(int i=0;i<Global.data.equip.Count;i++){
            if(Global.data.equip[i]==this.itemNo){
                Quit();
            }
        }
    }
    
    // Update is called once per frame
    void OnGUI()
    {

    }
    
}
