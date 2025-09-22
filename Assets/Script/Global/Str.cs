using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public static class Str
{
   
    public static string ItemTypeString(string type)
    {
        switch(type){
            case "weapon":
                return "무기";
            case "hat":
                return "모자";
            case "top":
                return "상의";
            case "bottom":
                return "하의";
            case "shoes":
                return "신발";
            default:
                return "";
        }
    }
    public static string StatTypeString(string type){
        switch(type){
            case "att":
                return "공격력";
            case "mhp":
                return "최대 HP";
            case "msp":
                return "최대 SP";
            case "sat":
                return "스킬 공격력";
            case "cat":
                return "치명타 추가 피해";
            case "def":
                return "방어력";
            case "criticalRate":
                return "치명타 확률";
            case "attInc":
                return "공격력 증가";
            case "mhpInc":
                return "HP 증가";
            case "satInc":
                return "스킬 공격력 증가";
            case "catInc":
                return "치명타 추가 피해 증가";
            case "defInc":
                return "방어력 증가";
            case "goldInc":
                return "골드 획득 증가";
            case "expInc":
                return "경험치 획득 증가";
            case "dropInc":
                return "드랍 확률 증가";
            default:
                return "";
        }
    }

    public static string LocalizedStr(string type,string str){
        var op = LocalizationSettings.StringDatabase.GetLocalizedStringAsync(type, str);

        if (op.IsDone) return op.Result;
        else return "";
    }
}