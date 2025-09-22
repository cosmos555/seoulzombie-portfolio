using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class AdsBuffButton : ButtonAnimation
{
    [SerializeField]
    private GameObject Screen;

    [SerializeField]
    private GameObject[] on;

    [SerializeField]
    private GameObject[] bulb;

    [SerializeField]
    private Image[] icon;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        float now = Time.time;
        for(int i=0;i<4;i++){
            
            
            int remain = Global.data.GetAdBuffRemain(i+1);
            if(remain > 0){
                if(!on[i].activeSelf) {
                    on[i].SetActive(true);
                    icon[i].color = new Color(1f,1f,1f,0.8f);
                }
            }
            else{
                if(on[i].activeSelf) {
                    on[i].SetActive(false);
                    icon[i].color = new Color(1f,1f,1f,0.4f);
                }
            }


            int exp = 0;
            int level = 0;

            switch(i+1){
                case 1:
                    level = Global.data.wealth.adBuffLevel1;
                    exp = Global.data.wealth.adBuffExp1;
                break;
                case 2:
                    level = Global.data.wealth.adBuffLevel2;
                    exp = Global.data.wealth.adBuffExp2;
                break;
                case 3:
                    level = Global.data.wealth.adBuffLevel3;
                    exp = Global.data.wealth.adBuffExp3;
                break;
                case 4:
                    level = Global.data.wealth.adBuffLevel4;
                    exp = Global.data.wealth.adBuffExp4;
                break;
            }
            
            int needExp = Global.info.AdBuffExp(level);

            if(exp>=needExp){
                if(!bulb[i].activeSelf) bulb[i].SetActive(true);
            }
            else{
                if(bulb[i].activeSelf) bulb[i].SetActive(false);
            }

        }
    }

    public override void Execute()
    {
        
        Screen.SetActive(true);
        
        
    }
}
