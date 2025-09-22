using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ActiveSpecExplain
{
    public string usingTime;
    public string coolTime;
    public string coolTimeRange;
    public string attDamage;
    public string attRate;
    public string satDamage;
    public string satRate;
    public string hp;
    public string mhp;
    public string lhp;
    public string count;
    public string rate;
    public string sp;
    public string minRange;
    public string maxRange;
    public string result;   //최종 표기를 위한 변수
    public ConditionDataExplain[] condition;

    public ActiveSpecExplain(ActiveSpec activeSpec){
        usingTime = "<color=#00ff00>"+(activeSpec.usingTime/1000f).ToString()+"</color>";
        coolTime = "<color=#00ff00>"+(activeSpec.coolTime/1000f).ToString()+"</color>";
        coolTimeRange = "<color=#00ff00>"+activeSpec.coolTimeRange.ToString()+"</color>";
        attDamage = "<color=#00ff00>"+activeSpec.attDamage.ToString()+"</color>";
        attRate = "<color=#00ff00>"+activeSpec.attRate.ToString()+"</color>";
        satDamage = "<color=#00ff00>"+activeSpec.satDamage.ToString()+"</color>";
        satRate = "<color=#00ff00>"+activeSpec.satRate.ToString()+"</color>";
        hp = "<color=#00ff00>"+activeSpec.hp.ToString()+"</color>";
        mhp = "<color=#00ff00>"+activeSpec.mhp.ToString()+"</color>";
        lhp = "<color=#00ff00>"+activeSpec.lhp.ToString()+"</color>";
        count = "<color=#00ff00>"+activeSpec.count.ToString()+"</color>";
        rate = "<color=#00ff00>"+activeSpec.rate.ToString()+"</color>";
        sp = "<color=#00ff00>"+activeSpec.sp.ToString()+"</color>";
        minRange = "<color=#00ff00>"+activeSpec.minRange.ToString()+"</color>";
        maxRange = "<color=#00ff00>"+activeSpec.maxRange.ToString()+"</color>";
        condition = new ConditionDataExplain[activeSpec.condition.Length];
        
        for(int i=0; i<activeSpec.condition.Length; i++){
            condition[i] = new ConditionDataExplain(activeSpec.condition[i]);
        }

        //최종 표기를 위한 변수
        result = "<color=#00ff00>" + (activeSpec.satDamage+activeSpec.attDamage).ToString("#,#0") + "</color>";
        result += "[";
        if(activeSpec.attRate>0f) result += "<sprite name=att><color=#ba00ff>"+Mathf.RoundToInt(activeSpec.attRate*100f) + "%</color>";
        if(activeSpec.satRate>0f) result += "<sprite name=sat><color=#00d2ff>"+Mathf.RoundToInt(activeSpec.satRate*100f) + "%</color>";
        result += "]";
    }
}