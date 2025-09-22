using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;
using TMPro;


public class OfflinePopup : Popup
{
    [SerializeField]
    private LocalizeStringEvent minText,adButtonText;

    [SerializeField]
    private TextMeshProUGUI mapText;

    [SerializeField]
    private SimpleEventButton okButton,adButton;

    [SerializeField]
    private Transform content;

    private int lastConn,now;
    

    private List<Stuff> rewardList = new List<Stuff>();

    // Start is called before the first frame update
    void Start()
    {    
        //오프라인 보상 관련 코드
        this.lastConn = Global.data.wealth.lastConn;
        this.now = Global.data.Timestamp();

        if(this.lastConn==0) {
            
            Exit();
            
        }
        else{
            if(Global.data.wealth.progress!=0){
                int offlineTime = this.now-this.lastConn;
                if(offlineTime>43200) offlineTime = 43200;    //최대치
                if(offlineTime<600) Exit(); //10분 미만은 보상 없음
                if(Global.data.wealth.kcMin<1) Exit();//분당 데이터가 없으면 보상 없음

                if(Global.data.wealth.adoff>0){
                    adButtonText.StringReference.SetReference("UI_String", "ad_recive2");
                    adButtonText.RefreshString();

                    okButton.gameObject.SetActive(false);
                }

                int hour = offlineTime/3600;
                int min = offlineTime%3600/60;
                int _min = offlineTime/60;

                int count = Global.data.wealth.kcMin;
                if(count>800) count = 800;
                count = count*_min;
                count = Mathf.FloorToInt(count*0.25f);

                int drop1 = count/100;
                int drop2 = 0;
                int drop3 = 0;
                if(drop1>112){
                    drop2 = drop1/112;
                    drop1 = drop1%112;
                }

                if(drop2>256){
                    drop3 = drop2/256;
                    drop2 = drop2%256;
                }

                int level = Global.data.wealth.progress;

                Stuff _reward = new Stuff();
                _reward.type = "wealth";        //경험치
                _reward.value = 3;
                _reward.count = count * Calc.MonsterExp(level,false,false);
                rewardList.Add(_reward);

                _reward = new Stuff();
                _reward.type = "wealth";        //골드
                _reward.value = 1;
                _reward.count = ((count/10)-1) * 100 + Calc.MonsterGold(level);
                rewardList.Add(_reward);

                _reward = new Stuff();
                _reward.type = "wealth";        //드랍박스1
                _reward.value = 15;
                _reward.count = drop1;
                rewardList.Add(_reward);

                if(drop2>0){
                    _reward = new Stuff();
                    _reward.type = "wealth";        //드랍박스2
                    _reward.value = 16;
                    _reward.count = drop2;
                    rewardList.Add(_reward);
                }

                if(drop3>0){
                    _reward = new Stuff();
                    _reward.type = "wealth";        //드랍박스3
                    _reward.value = 17;
                    _reward.count = drop3;
                    rewardList.Add(_reward);
                }

                
                minText.StringReference.Arguments = new[]{new {hour=hour,min=min}};
                minText.StringReference.SetReference("UI_String", "n_min");
                minText.RefreshString();

                DB_Map map = DB_Map.Entity(Global.data.wealth.progress);

                DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
        
                string mapname = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);


                mapText.text = mapname;
                

                foreach(Stuff reward in rewardList){
                    StuffButton stuff = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, this.content).GetComponent<StuffButton>();

                    stuff.stuff.type = reward.type;
                    stuff.stuff.value = reward.value;
                    stuff.stuff.count = reward.count;
                    stuff.JustView = true;
                }

            }
            else{
                Exit();
            }

        }

        okButton.callback = ()=>{
            if(Global.data.wealth.progress!=0){

                this.GiveReward();

            }
        };

        adButton.callback = ()=>{
            bool confirm = false;

            if(Global.data.wealth.progress!=0){
                if(Global.data.wealth.adoff==0){
                    Global.googleAds.ShowRewardedAd((reward)=>{
                        this.GiveReward(1.5f);
                    });
                }
                else{
                    this.GiveReward(1.5f);
                }
                
            }
        };
    }

    public override void Quit(){
        if(body==null) body = this.gameObject;
        
        
        body.transform.DOScale(new Vector3(0.1f,0.1f,0.1f),0.1f).SetEase(Ease.InBack).OnComplete(()=>{
            Exit();
        });
        
        
    }

    void Exit(){
        Global.data.OfflineReward = true;
        Destroy(this.gameObject);
    }

    void GiveReward(float rate = 1f){
        List<Stuff> rList = new List<Stuff>();
        for(int i=0;i<rewardList.Count;i++){
            rList.Add(rewardList[i]);
        }

        if(rate != 1f){
            for(int i=0;i<rList.Count;i++){
                rList[i].count = (long)Mathf.Floor(rList[i].count * rate);
            }
        }

        Global.data.PlayerGetStuffs(rList);
        rewardList = new List<Stuff>();

        GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
        popup.GetComponent<LightRewardPopup>().Rewards = rList;

        int offlineTime = this.now-this.lastConn;
        if(offlineTime>43200) offlineTime = 43200; 
        int _min = offlineTime/60;

        Global.data.PlayerGetWealth(78,_min); 

        Global.data.PlayerSetWealth(77,this.now);
        Global.data.SaveDicAdd("wealth",true);
        Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   
}
