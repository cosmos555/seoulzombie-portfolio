using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class AttendanceRewardButton : ButtonAnimation
{
    [SerializeField]
    private LocalizeStringEvent dayText;

    [SerializeField]
    private int day;

    [SerializeField]
    private GameObject cover,check,ad;

    [SerializeField]
    private StuffButton reward;

    [SerializeField]
    private string passName = "attendance";

    private void Start()
    {
        base.Start();

        dayText.StringReference.Arguments = new[]{new {day=this.day}};
        dayText.StringReference.SetReference("UI_String", "n_day");
        dayText.RefreshString();
    }
 
    void OnGUI(){
        base.OnGUI();

        if(Global.data.pass[passName].check[this.day-1]==2){
            if(!cover.activeSelf) cover.SetActive(true);
            if(!check.activeSelf) check.SetActive(true);
            if(ad.activeSelf) ad.SetActive(false);
        }
        else if(Global.data.pass[passName].check[this.day-1]==1){
            if(cover.activeSelf) cover.SetActive(false);
            if(check.activeSelf) check.SetActive(false);
            if(!ad.activeSelf) ad.SetActive(true);
        }
        else if(Global.data.pass[passName].prog >= this.day){
            if(cover.activeSelf) cover.SetActive(false);
            if(check.activeSelf) check.SetActive(false);
            if(ad.activeSelf) ad.SetActive(false);
        }
        else{
            if(!cover.activeSelf) cover.SetActive(true);
            if(check.activeSelf) check.SetActive(false);
            if(ad.activeSelf) ad.SetActive(false);
        }

    }

    public override void Execute()
    {
        
        if(!cover.activeSelf){
            if(ad.activeSelf){
                Global.googleAds.ShowRewardedAd((reward)=>{    
                    Receive();
                });
            }
            else{
                Receive();
            }
        }
    }

    public void Receive(){
        List<Stuff> rewardList = new List<Stuff>();
        
        rewardList.Add(reward.stuff);
        

        Global.data.PlayerGetStuffs(rewardList);

        GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
        popup.GetComponent<LightRewardPopup>().Rewards = rewardList;

        if(passName == "newAttendance")
            Global.data.pass[passName].check[this.day-1] += 2;
        else
            Global.data.pass[passName].check[this.day-1] += 1;

        Global.data.SaveDicAdd("pass",true);
    }
}
