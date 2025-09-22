using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;
using TMPro;

public class Gauge : MonoBehaviour
{
    [SerializeField]
    private RectTransform bar,border;


    private bool inAnimate = false;

    [SerializeField]
    private bool percent = false,numberFormat = false;

    [SerializeField]
    private bool action = true;

    
    [SerializeField]
    private TextMeshProUGUI text;

    
    private long max=-1,min=-1,value;


    private float maxWidth;

    private bool first = false;


    private float rate;
    public float Rate{
        get{return 1f-rate;}
    }

    void Start()
    {

        maxWidth = this.border.rect.width;
        
        bar.offsetMax = new Vector2(-maxWidth,0);
    }

    public void Set(){
        maxWidth = this.border.rect.width;
        this.rate = 0f;
        if(max-min > 0) this.rate = 1-(float)(value-min)/(float)(max-min);
        
        if(this.rate>1) this.rate = 1f;
        else if(this.rate<0) this.rate = 0f;
        bar.offsetMax = new Vector2(-maxWidth*this.rate,0);

        if(this.numberFormat)
            text.text = Calc.NumberStr(value-min) +" / "+Calc.NumberStr(max-min);
        else
            text.text = (value-min).ToString("#,#0") +" / "+(max-min).ToString("#,#0");

    }
    // Update is called once per frame
    void OnGUI()
    {
        if(!first){
            first = true;
            Set();
        }
    }

    void Reaction(){
        if(action){
            if(!inAnimate){
                inAnimate = true;

                this.transform.DOScale(0.9f,0f).OnComplete(()=>{
                    this.transform.DOScale(1f,0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                        inAnimate = false;
                    });
                });
            }
        }
        
    }


    public void SetGauge(long max){
        SetGauge(max,0);
    }
    public void SetGauge(long max, long min){
        if(this.max == max && this.min == min) return;
        this.max = max;
        this.min = min;
        Set();
    }
    public void SetValue(){
        SetValue(this.min);
    }
    public void SetValue(long value){
        if(this.value == value) return;
        this.value = value;
        Reaction();
        Set();
    }
    public void SetValue(long value, long max, long min){
        if(this.value == value && this.max == max && this.min == min) return;
        this.value = value;
        this.max = max;
        this.min = min;
        Reaction();
        Set();
    }
}
