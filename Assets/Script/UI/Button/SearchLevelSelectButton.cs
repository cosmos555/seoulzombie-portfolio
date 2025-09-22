using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class SearchLevelSelectButton : ButtonAnimation
{
    [SerializeField]
    private int level = 1;
    public int Level{
        get{return level;}
        set{level=value;}
    }
    [SerializeField]
    private LocalizeStringEvent text;
    [SerializeField]
    private GameObject lockImage;

    private SearchMissionInfo missionInfo;
    public SearchMissionInfo MissionInfo{
        get{return missionInfo;}
        set{missionInfo=value;}
    }


    private void Start()
    {
        base.Start();

        text.StringReference.Arguments = new[]{new {level=level}};
        text.StringReference.SetReference("UI_String", "nstep");
        text.RefreshString();
    }
 
    void OnGUI(){
        base.OnGUI();
        if(Global.data.wealth.search_level+1 < level){
            if(!lockImage.activeSelf)
                lockImage.SetActive(true);
        }
        else{
            if(lockImage.activeSelf)
                lockImage.SetActive(false);
        }
    }

    public override void Execute()
    {
        if(Global.data.wealth.search_level+1 >= level)
            this.missionInfo.SetLevel(level);
        else
            Global.controller.SmallNotice("need_before_map");
    }
}
