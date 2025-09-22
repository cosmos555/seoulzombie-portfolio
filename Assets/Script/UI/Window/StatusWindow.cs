using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class StatusWindow : Window
{
    [SerializeField]
    private bool active = false;


    [SerializeField]
    private SimpleEventButton detailButton;

    [SerializeField]
    private RectTransform detailView;

    [SerializeField]
    private TextMeshProUGUI detailText;

    private bool detail = false;

    private float detailTick = 0f;


    // Start is called before the first frame update
    void Start()
    {
       detailButton.callback = () => {
              detail = !detail;
              Refresh();
        };
    }

    public void Refresh(bool onoff){
        detail = onoff;
        Refresh();
    }
    void Refresh(){
        if(detail)
        {
            detailView.DOAnchorPosX(10f,0.3f).SetEase(Ease.OutCubic).OnComplete(()=>{
                
            });
        }
        else{
            detailView.DOAnchorPosX(450f,0.3f).SetEase(Ease.OutCubic).OnComplete(()=>{
                
            });
        }
        
    }


    // Update is called once per frame
    void OnGUI()
    {
        if(this.gameObject.activeSelf!=this.active)
        {
            if(this.gameObject.activeSelf)
            {
                SetDetail();
                
            }
            this.active = this.gameObject.activeSelf;
        }

        float now = Time.time;
        if(now - detailTick > 1f)
        {
            SetDetail();
        }

    }

    void SetDetail(){
        string viewText = "";
        Stat s1 = Global.player.rStat;
        Stat s2 = Global.data.addedStat;
        var sType = s1.GetType();
        var fields = sType.GetFields();
        foreach(var member in fields) {  //능력치 더하기
            viewText += Str.LocalizedStr("UI_String", member.Name)+"\n";

            if(member.GetValue(s2) is Int64){
                if(System.Convert.ToInt64(member.GetValue(s2))!=0)
                    viewText += "<color=#00FF00>";
                else
                    viewText += "<color=#FFFFFF>";
            }
            else if(member.GetValue(s2) is Int32){
                if(System.Convert.ToInt32(member.GetValue(s2))!=0)
                    viewText += "<color=#00FF00>";
                else
                    viewText += "<color=#FFFFFF>";
            }
            else if(member.GetValue(s2) is Single){
                if(System.Convert.ToSingle(member.GetValue(s2))!=0f)
                    viewText += "<color=#00FF00>";
                else
                    viewText += "<color=#FFFFFF>";
            }

            if(member.GetValue(s1) is Int64){
                viewText += System.Convert.ToInt64(member.GetValue(s1)).ToString("#,#0");
            }
            else if(member.GetValue(s1) is Int32){
                viewText += System.Convert.ToInt32(member.GetValue(s1)).ToString("#,#0");
            }
            else if(member.GetValue(s1) is Single){
                if(member.Name=="moveSpeed")
                    viewText += System.Convert.ToSingle(member.GetValue(s1)).ToString("F2");
                else
                    viewText += (System.Convert.ToSingle(member.GetValue(s1))*100).ToString("F2")+"%";
            }
            viewText += "</color>\n";
        }
        detailText.text = viewText;
        detailTick = Time.time;
    }

    
}
