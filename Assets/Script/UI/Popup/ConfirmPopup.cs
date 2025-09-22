using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class ConfirmPopup : Popup
{
    public delegate void func();
    private func callback;
    public func Callback{
        get{
            return callback;
        }
        set{
            callback = value;
        }
    }

    [SerializeField]
    private LocalizeStringEvent content;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        
        
    }


    // Update is called once per frame
    void OnGUI()
    {       
        

    }

    public void SetContent(string key){
        content.StringReference.SetReference("UI_String", key);
        content.RefreshString();
    }

    public void Confirm(){
        if(callback!=null) callback();
        Quit();
    }
    
}
