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

public class SmallExplainPopup : Popup
{
    [SerializeField]
    private Vector3 pos = new Vector3(0f,0f,0f);
    public Vector3 Pos{
        get{
            return pos;
        }
        set{
            pos = value;
        }
    }
    [SerializeField]
    private string content;
    public string Content{
        get{
            return content;
        }
        set{
            content = value;
        }
    }
    [SerializeField]
    private LocalizeStringEvent stringEvent;


    private RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
        rectTransform = this.body.GetComponent<RectTransform>();
        

        Vector2 pivot = new Vector2(0f,0f);
        if(pos.x>0f)
            pivot.x=1f;
        if(pos.y>0f)
            pivot.y=1f;
        

        rectTransform.pivot = pivot;
        rectTransform.anchoredPosition = pos;

        stringEvent.StringReference.SetReference("SmallExplain", content);
        stringEvent.RefreshString();

    }
 
 
    // Update is called once per frame
    void OnGUI()
    {
       
        
    }

    
}
