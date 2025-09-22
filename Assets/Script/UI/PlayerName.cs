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

public class PlayerName : MonoBehaviour
{
    private int _level = 0;

    void Start()
    {
        
    }

  
    void OnGUI()
    {
       
       Refresh();
        
    }

    public void Refresh(){
        Refresh(false);
    }
    public void Refresh(bool force){
        int level = Global.data.level;

        if(force == false && level == _level) return;
        this.GetComponent<Text>().text = "LV."+level+" "+Global.data.nickname;
        _level = level;
    }


}