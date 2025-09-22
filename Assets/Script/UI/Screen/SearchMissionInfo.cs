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

public class SearchMissionInfo : ScreenPopup
{
    private int level = 1;
    [SerializeField]
    private LocalizeStringEvent nlevel;
    [SerializeField]
    private GameObject text;
    [SerializeField]
    private ReenterButton enterButton;

    [SerializeField]
    private GameObject searchLevelButton,listContent;


    [SerializeField]
    private SweepButton sweepButton;
  
    void Start()
    {
        this.level = PlayerPrefs.GetInt("SearchLevel",1);
        SetLevel(this.level);

        int max = Global.info.SearchMaxLevel;
        SearchMissionInfo missionInfo = this.GetComponent<SearchMissionInfo>();
        for(int x=0;x<max;x++){
            GameObject obj = Instantiate(searchLevelButton);
            obj.transform.SetParent(listContent.transform,false);
            SearchLevelSelectButton button = obj.GetComponent<SearchLevelSelectButton>();
            button.Level = x+1;
            button.MissionInfo = missionInfo;
        }

        int posy = (Global.data.wealth.search_level-1);
        if(posy<0)posy=0;
        listContent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0,posy*130);
    }
  
    void OnGUI()
    {
       
        
    }

    void OnEnable(){
        this.level = PlayerPrefs.GetInt("SearchLevel",1);
        SetLevel(this.level);
    }

    public void SetLevel(int level){
        this.level = level;
        PlayerPrefs.SetInt("SearchLevel",level);
        nlevel.StringReference.Arguments = new[]{new {level=level}};
        nlevel.StringReference.SetReference("UI_String", "nstep");
        nlevel.RefreshString();
        enterButton.level=level;

        if(Global.data.wealth.search_level>=level){
            sweepButton.Lock(false);
            sweepButton.Level = level;
        }
        else{
            sweepButton.Lock(true);
            sweepButton.Level = 0;
        }

        text.transform.DOScale(new Vector3(1.1f,1.1f,1.1f),0f).OnComplete(()=>{
            text.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                
            });

        });
    }

}
