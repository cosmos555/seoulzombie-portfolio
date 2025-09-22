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

public class ClearingResultPopup : Popup
{
    private int mapNo = -1;
    public int MapNo{
        get{return mapNo;}
        set{mapNo = value;}
    }

    private string result;
    public string Result{
        get{return result;}
        set{result = value;}
    }

    [SerializeField]
    private LocalizeStringEvent resultText;

    [SerializeField]
    private Text mapName;

    
    [SerializeField]
    private MoveMapButton enterButton, beforeButton;

    [SerializeField]
    private SimpleEventButton confirmButton;


    [SerializeField]
    private StuffButton[] stuffButtons;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        this.confirmButton.callback = ()=>{
            Global.controller.Timer.gameObject.SetActive(false);
            Global.controller.BreakthroughModeOff();
            Global.controller.SetHideOnMission(true);
            this.Quit();
        };

        if(mapNo==-1)
            Quit();
        else{
            var map = DB_Map.Entity(mapNo);
            if(map != null){
                DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
                
                string mapName = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);


                this.mapName.text = mapName;
            }
            map = DB_Map.Entity(mapNo+1);
            if(map !=null){
                enterButton.mapNo = mapNo+1;
            }
            else{
                this.enterButton.gameObject.SetActive(false);
            }
            this.beforeButton.mapNo = mapNo-1;

            if(result == "success"){
                //보상 표기
                Stuff[] stuffs = Global.info.GetClearingReward();
                for(int i=0; i<stuffs.Length; i++){
                    stuffButtons[i].stuff = stuffs[i];
                }
                Global.data.PlayerGetStuffs(stuffs);
                this.beforeButton.gameObject.SetActive(false);
                Global.data.QuestCheckByNo(5);

                if(Global.controller.BreakthroughMode){
                    this.confirmButton.GetComponent<ButtonAnimation>().AutoExecute(false);
                    this.enterButton.GetComponent<ButtonAnimation>().AutoExecute();
                }
                else{
                    this.confirmButton.GetComponent<ButtonAnimation>().AutoExecute();
                    this.enterButton.GetComponent<ButtonAnimation>().AutoExecute(false);
                }
                Global.soundManager.Play("ResultSuccess");
            }
            else if(result == "failed"){
                for(int i=0;i<stuffButtons.Length;i++){
                    stuffButtons[i].gameObject.SetActive(false);
                }
                resultText.StringReference.SetReference("UI_String", "clearing_failed");
                resultText.RefreshString();
                this.confirmButton.gameObject.SetActive(false);
                this.enterButton.gameObject.SetActive(false);

                Global.controller.BreakthroughModeOff();
                Global.soundManager.Play("ResultFailed");
            }
            
        }

        
    }

    
    // Update is called once per frame
    void OnGUI()
    {
       

    }
    
}
