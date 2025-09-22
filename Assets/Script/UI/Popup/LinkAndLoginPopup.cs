using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class LinkAndLoginPopup : Popup
{
    
    [SerializeField]
    private LocalizeStringEvent content;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
     
        #if UNITY_ANDROID
            this.content.StringReference.SetReference("UI_String", "already_linked");
            this.content.RefreshString();
        #elif UNITY_IOS
            this.content.StringReference.SetReference("UI_String", "already_linked_ios");
            this.content.RefreshString();
        #endif
    }

    // Update is called once per frame
    void Update()
    {
       
        
    }


}
