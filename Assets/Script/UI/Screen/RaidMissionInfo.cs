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

public class RaidMissionInfo : ScreenPopup
{
    private long raidScore = -1;

    [SerializeField]
    private SweepButton sweepButton;

    [SerializeField]
    private ReenterButton enterButton;

    [SerializeField]
    private GameObject imageLayout,raidEnd;

    [SerializeField]
    private TextMeshProUGUI rankText,myrank;

    [SerializeField]
    private LocalizeStringEvent prepareText,endTimeText;

    private float rankTime = 0f;

  
    void Start()
    {

    }
  
    void OnGUI()
    {
        if(Global.data.wealth.raid_highscore != raidScore){
            raidScore = Global.data.wealth.raid_highscore;
            if(raidScore!=0){
                sweepButton.Lock(false);
                sweepButton.Level = raidScore;
            }
            else{
                sweepButton.Lock(true);
            }

        }
        this.SetRaidEnable();
        this.GetRankData();
    }
    void GetRankData(){
        float now = Time.time;

        if(now - rankTime > 60f || rankTime == 0f){
            rankText.text = "";
            myrank.text = "-";
            Global.data.GetRaidLeaderboard((leaderboard)=>{
                foreach (var entry in leaderboard)
                {
                    rankText.text += (entry.Position+1) + Str.LocalizedStr("UI_String","nrank")+" : "+ entry.DisplayName +" "+ Calc.NumberStr((long)entry.StatValue*10000) +"\n";
                }
            },10);
            Global.data.GetRaidAroundLeaderboad((leaderboard)=>{
                foreach (var entry in leaderboard)
                {
                    if(entry.StatValue != 0){
                        myrank.text = (entry.Position+1) + Str.LocalizedStr("UI_String","nrank")+" "+ Calc.NumberStr((long)entry.StatValue*10000);
                    }
                    
                }
            },1);
            rankTime = now;
        }
    }
    void OnEnable(){
        this.GetRankData();
    }
    void SetRaidEnable(){
        int dayofweek = Global.data.GetDayOfWeek();
        int nowhour = Global.data.GetHour();
        if(dayofweek == 1 && nowhour >= 0 && nowhour < 12){
            if(imageLayout.activeSelf)
                imageLayout.SetActive(false);
            if(!raidEnd.activeSelf)
                raidEnd.SetActive(true);
            if(sweepButton.gameObject.activeSelf)
                sweepButton.gameObject.SetActive(false);
            if(enterButton.gameObject.activeSelf)
                enterButton.gameObject.SetActive(false);

            int hour = 11 - nowhour;
            int min = 59 - Global.data.GetMin();
            int sec = 59 - Global.data.GetSec();

            prepareText.StringReference.Arguments = new[]{new {value=hour.ToString("D2")+":"+min.ToString("D2")+":"+sec.ToString("D2")}};
            prepareText.StringReference.SetReference("UI_String", "prepare_raid");
            prepareText.RefreshString();
        }
        else{
            if(!imageLayout.activeSelf)
                imageLayout.SetActive(true);
            if(raidEnd.activeSelf)
                raidEnd.SetActive(false);
            if(!sweepButton.gameObject.activeSelf)
                sweepButton.gameObject.SetActive(true);
            if(!enterButton.gameObject.activeSelf)
                enterButton.gameObject.SetActive(true);
            
            int day = 7 - dayofweek;
            day = day%7;
            int hour = 23 - nowhour;
            int min = 59 - Global.data.GetMin();
            int sec = 59 - Global.data.GetSec();

            endTimeText.StringReference.Arguments = new[]{new {day=day,time=hour.ToString("D2")+":"+min.ToString("D2")+":"+sec.ToString("D2")}};
            endTimeText.StringReference.SetReference("UI_String", "raid_end_time");
            endTimeText.RefreshString();
        }
    }


}
