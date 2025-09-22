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

public class LightRewardPopup : Popup
{

    [SerializeField]
    private List<Stuff> rewards;
    public List<Stuff> Rewards{
        get{return rewards;}
        set{rewards = value;}
    }

    [SerializeField]
    private GameObject stuffPrefab;

    [SerializeField]
    private Transform stuffParent;

    [SerializeField]
    private RectTransform rt;

    private float birthTime;
    private float lifeTime = 1.5f;

    private int lrpcount = 0;
    private float y = 0f;
    private float targetY = 0f;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
        for(int i=0;i<rewards.Count;i++){
            GameObject stuff = Instantiate(stuffPrefab, stuffParent);
            StuffButton stuffButton = stuff.GetComponent<StuffButton>();
            stuffButton.stuff = rewards[i];
            stuffButton.JustView = true;
        }
        
        
        birthTime = Time.time;

        Global.controller.LRPCount += 1;
        lrpcount = Global.controller.LRPCount;

    
    }

    
    // Update is called once per frame
    void OnGUI()
    {
        float now = Time.time;
        if(now - birthTime > lifeTime){
            Quit();
        }
        if(lrpcount < Global.controller.LRPCount){
            targetY += 200f * (Global.controller.LRPCount - lrpcount);
            lrpcount = Global.controller.LRPCount;
        }
        y = Mathf.Lerp(y,targetY,Time.deltaTime*5f);
        rt.anchoredPosition = new Vector2(0f,y);
    }
    
}
