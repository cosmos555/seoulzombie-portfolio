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

public class ClearingPopup : Popup
{
    private int mapNo = -1;
    public int MapNo{
        get{return mapNo;}
        set{mapNo = value;}
    }

    [SerializeField]
    private Text mapName;

    [SerializeField]
    private MoveMapButton enterButton;

    [SerializeField]
    private StuffButton[] stuffButtons;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        if(mapNo==-1)
            Quit();
        else{
            var map = DB_Map.Entity(mapNo);
            if(map != null){

                
                DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
                
                string mapName = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);


                this.mapName.text = mapName;
            }
            enterButton.mapNo = mapNo;

            //보상 표기
            Stuff[] stuffs = Global.info.GetClearingReward();
            for(int i=0; i<stuffs.Length; i++){
                stuffButtons[i].stuff = stuffs[i];
            }
        }
        
    }

   
    // Update is called once per frame
    void OnGUI()
    {       
        float now = Time.time * 1000;

    }
    
}
