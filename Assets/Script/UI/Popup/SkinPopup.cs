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

public class SkinPopup : Popup
{
    
    public int skinNo=0;
    
    [SerializeField]
    private SkinEquipButton equipButton, unequipButton;

    [SerializeField]
    Image image;

    [SerializeField]
    private GameObject promotionButton;

    [SerializeField]
    private SimpleEventButton upgradeButton;

    [SerializeField]
    private DiceStat diceStat;

    [SerializeField]
    private LocalizeStringEvent name,type;


    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
        this.Refresh();
        
        equipButton.skinNo = skinNo;
        unequipButton.skinNo = skinNo;

        upgradeButton.callback = ()=>{

            this.Upgrade();
        };
    }
    public void Upgrade(){
        int grade = diceStat.GetStat().Count;
        if(grade <= 1){
            if(Global.data.wealth.relic>=1000){
                ConfirmPopup confirm = Global.controller.Confirm("skin_upgrade_alert");
                confirm.Callback = ()=>{
                    Global.data.PlayerGetWealth(81,-1000);
                

                    Global.data.skin[skinNo].stat.Add(new StatPair());

                    Global.data.SaveDicAdd("wealth");
                    Global.data.SaveDicAdd("skin",true);
                    
                    this.Emphasis();
                    this.Refresh();
                };
                
            }
            else{
                Global.controller.SmallNotice("not_enough_relic");
            }

        }
    }
 
    void Refresh(){
        var skin = DB_Skin.Entity(this.skinNo);
        if(skin != null){
            

            this.image.sprite = Global.data.itemIcon.row[skin.icon].img[Global.data.Gender()];
            
            
            name.StringReference.SetReference("ItemName", skin.name);
            name.RefreshString();

            type.StringReference.SetReference("UI_String", skin.type);
            type.RefreshString();


            equipButton.skinNo = skinNo;
            unequipButton.skinNo = skinNo;
           
            diceStat.SetStat(Global.data.skin[skinNo].stat);

            int grade = diceStat.GetStat().Count;

            if(grade <= 1)
                this.upgradeButton.gameObject.SetActive(true);
            else
                this.upgradeButton.gameObject.SetActive(false);


            var player = Global.player;
            var e = player.equipSkin.GetType().GetField(skin.type);
            if(this.skinNo == (int)e.GetValue(player.equipSkin)) {
                this.equipButton.gameObject.SetActive(false);
                this.unequipButton.gameObject.SetActive(true);
            }


            //미보유일 경우
            if(Global.data.skin[this.skinNo].count<=0){
                this.equipButton.gameObject.SetActive(false);
                this.unequipButton.gameObject.SetActive(false);
                this.upgradeButton.gameObject.SetActive(false);
                this.promotionButton.gameObject.SetActive(false);
            }
            
        }
    }
    
    void OnStringChanged(string s)
    {
    }
    // Update is called once per frame
    void OnGUI()
    {
       
        
    }

    
}
