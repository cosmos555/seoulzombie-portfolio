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

public class CombatPopup : Popup
{

    [SerializeField]
    private RectTransform rt;

    [SerializeField]
    private LocalizeStringEvent combatText;

    public long bValue=0, nValue=0;

    private float birthTime;
    private float lifeTime = 1.5f;

    private float y = 0f;
    private float targetY = 0f;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
        this.rt = GetComponent<RectTransform>();
        

        birthTime = Time.time;

        long diff = nValue - bValue;
        if(diff>0){
            combatText.StringReference.Arguments = new[]{new {value=Calc.NumberStr(nValue)}};
            combatText.StringReference.SetReference("UI_String", "combat_value_up_value");
            combatText.RefreshString();
        }
        else{
            combatText.StringReference.Arguments = new[]{new {value=Calc.NumberStr(nValue)}};
            combatText.StringReference.SetReference("UI_String", "combat_value_down_value");
            combatText.RefreshString();
        }
        

    }

    
    // Update is called once per frame
    void OnGUI()
    {
        float now = Time.time;
        if(now - birthTime > lifeTime){
            Quit();
        }
        y = Mathf.Lerp(y,targetY,Time.deltaTime*5f);
        rt.anchoredPosition = new Vector2(0f,y);
    }
    
}
