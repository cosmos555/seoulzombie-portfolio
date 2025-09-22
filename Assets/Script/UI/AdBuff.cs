using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AdBuff : MonoBehaviour
{
    [SerializeField]
    private SimpleEventButton adButton,levelupButton,freeButton;

    [SerializeField]
    private GameObject on;

    [SerializeField]
    private TextMeshProUGUI timeText,levelText,rateText;

    [SerializeField]
    private Gauge gauge;

    [SerializeField]
    private int no;

    private int buffExp = 0,level = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        freeButton.callback = ()=>{
            this.ExecuteBuff();
        };
        adButton.callback = ()=>{

            Global.googleAds.ShowRewardedAd((reward)=>{
                this.ExecuteBuff();
            });

            
        };

        levelupButton.callback = ()=>{
            if(this.buffExp>=Global.info.AdBuffExp(this.level)){
                this.buffExp -= Global.info.AdBuffExp(this.level);
                this.level++;
                switch(no){
                    case 1:
                        Global.data.PlayerSetWealth(41,this.buffExp);
                        Global.data.PlayerSetWealth(63,this.level);
                    break;
                    case 2:
                        Global.data.PlayerSetWealth(42,this.buffExp);
                        Global.data.PlayerSetWealth(64,this.level);
                    break;
                    case 3:
                        Global.data.PlayerSetWealth(43,this.buffExp);
                        Global.data.PlayerSetWealth(65,this.level);
                    break;
                    case 4:
                        Global.data.PlayerSetWealth(44,this.buffExp);
                        Global.data.PlayerSetWealth(66,this.level);
                    break;
                }
                Global.data.CalcAddedStat();
                Global.data.SaveDicAdd("wealth");
            }
        };
    }

    void ExecuteBuff(){
        int buffTime = 60*30;
        switch(no){
            case 1:
                Global.data.PlayerSetWealth(37,buffTime);
            break;
            case 2:
                Global.data.PlayerSetWealth(38,buffTime);
            break;
            case 3:
                Global.data.PlayerSetWealth(39,buffTime);
            break;
            case 4:
                Global.data.PlayerSetWealth(40,buffTime);
            break;
        }
        Global.data.CalcAddedStat();
        Global.data.SaveDicAdd("wealth",true);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float now = Global.data.LocalTimeStamp();
        int buffTime=0;
        switch(no){
            case 1:
                this.buffExp = Global.data.wealth.adBuffExp1;
                this.level = Global.data.wealth.adBuffLevel1;
            break;
            case 2:
                this.buffExp = Global.data.wealth.adBuffExp2;
                this.level = Global.data.wealth.adBuffLevel2;
            break;
            case 3:
                this.buffExp = Global.data.wealth.adBuffExp3;
                this.level = Global.data.wealth.adBuffLevel3;
            break;
            case 4:
                this.buffExp = Global.data.wealth.adBuffExp4;
                this.level = Global.data.wealth.adBuffLevel4;
            break;
        }
        int remain = Global.data.GetAdBuffRemain(no);
        if(remain > 0){
            if(!on.activeSelf) on.SetActive(true);
            if(!timeText.gameObject.activeSelf) timeText.gameObject.SetActive(true);
            if(!levelupButton.gameObject.activeSelf) levelupButton.gameObject.SetActive(true);
            if(adButton.gameObject.activeSelf) adButton.gameObject.SetActive(false);
            if(freeButton.gameObject.activeSelf) freeButton.gameObject.SetActive(false);
            
            if(remain == 999999999)
            {
                timeText.text = "∞";
            }
            else{
                int min = remain/60;
                int sec = remain%60;
                timeText.text = min.ToString("D2")+"m "+sec.ToString("D2")+"s";
            }
        }
        else{
            if(on.activeSelf) on.SetActive(false);
            if(timeText.gameObject.activeSelf) timeText.gameObject.SetActive(false);
            if(levelupButton.gameObject.activeSelf) levelupButton.gameObject.SetActive(false);
            if(this.buffExp>0){
                if(!adButton.gameObject.activeSelf) adButton.gameObject.SetActive(true);
                if(freeButton.gameObject.activeSelf) freeButton.gameObject.SetActive(false);
            }
            else{
                if(adButton.gameObject.activeSelf) adButton.gameObject.SetActive(false);
                if(!freeButton.gameObject.activeSelf) freeButton.gameObject.SetActive(true);
            }
        }

        //레벨표기
        if(Global.info.AdBuffMaxLevel<this.level+1){
            levelText.text = "Lv.MAX";
            this.level = Global.info.AdBuffMaxLevel;
        }
        else
        {
            levelText.text = "Lv."+(this.level+1).ToString();
        }

        //증가 비율 표기
        rateText.text = (Global.info.AdBuffRate(this.level)*100).ToString("F1")+"%";

        int _exp = Global.info.AdBuffExp(this.level);
        gauge.SetValue(this.buffExp,_exp,0);
        
        if(gauge.Rate>=1f)
            levelupButton.Active = true;
        else
            levelupButton.Active = false;
        
            
    }
}
