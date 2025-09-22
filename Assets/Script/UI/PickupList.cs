using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;
using TMPro;

public class PickupList : MonoBehaviour
{
    private List<int> list;
    public List<int> List{
        get{
            return list;
        }
        set{
            list = value;
            SetList();
        }
    }

    [SerializeField]
    private LocalizeStringEvent limitText;

    
    [SerializeField]
    private SummonWindow window;

    [SerializeField]
    private GameObject upIcon;

    [SerializeField]
    private Transform content;

    private float secTime = 0f;

    void Start()
    {
       
    }

    void SetList(){
        foreach(Transform child in content){
            Destroy(child.gameObject);
        }

        if(list!=null){
            foreach(int i in list){
                var obj = Instantiate(Global.controller.prefabList["Stuff"]).GetComponent<StuffButton>();
                obj.transform.SetParent(content);
                obj.transform.localScale = Vector3.one;
                obj.transform.localPosition = Vector3.zero;
                obj.GetComponent<RectTransform>().sizeDelta = new Vector2(160,160);
                obj.BoxSize = 160;
                Instantiate(this.upIcon,obj.transform);
                Stuff stuff = new Stuff();
                stuff.type = "active";
                stuff.value = i;
                stuff.count = 1;
                obj.stuff = stuff;
                obj.JustView = true;
            }
        }
    }

   
    void Update(){

        if(Time.time - secTime > 1f){
            int daily = Global.data.Daily();

            if(daily<window.PickupDC.startDate || window.PickupDC.endDate<daily){
                window.Tap = "skill";
            }
            int endDate = window.PickupDC.endDate;
            if(endDate!=0){
                var span = new DateTime(endDate/10000,endDate/100%100,endDate%100,0,0,0).ToUniversalTime() - DateTime.Now.ToUniversalTime();
                int timestamp = (int)span.TotalSeconds;


                int remain = timestamp + 86400;

                if(remain<0) remain = 0;

                int day = Mathf.FloorToInt(remain / 86400);
                int hour = Mathf.FloorToInt((remain % 86400) / 3600);
                int min = Mathf.FloorToInt(((remain % 86400) % 3600) / 60);
                int sec = Mathf.FloorToInt(((remain % 86400) % 3600) % 60);

                limitText.StringReference.Arguments = new[]{new {day=day,time=hour.ToString("D2")+":"+min.ToString("D2")+":"+sec.ToString("D2")}};

                limitText.StringReference.SetReference("UI_String", "remain_timeout");
                limitText.RefreshString();

                secTime = Time.time;
            }
            
        }

        
    }

    
}
