using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class NoticePopupInLoad : Popup
{
    [SerializeField]
    private LocalizeStringEvent content;

    [SerializeField]
    private Text contentText;

    [SerializeField]
    private GameObject quitButton,exitButton,storeButton;

    [SerializeField]
    private SimpleEventButton laterButton;


    
    public delegate void func();
    public func callback;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        Global.pause = true;
        
        laterButton.callback = ()=>{
            Global.pause = false;
            if(callback != null) callback();
            this.Quit();
        };
    }

    // Update is called once per frame
    void Update()
    {

        
    }

    public void Set(string key, bool exit=false, bool directly = false,bool store = false,bool later = false){

        if(!directly){
            content.StringReference.SetReference("UI_String", key);
            content.RefreshString();
        }
        else{
            contentText.text = key;
        }
        
        if(store){
            quitButton.SetActive(false);
            exitButton.SetActive(false);
            storeButton.SetActive(true);
        }
        else if(exit){
            quitButton.SetActive(false);
            exitButton.SetActive(true);
            storeButton.SetActive(false);
        }
        else{
            quitButton.SetActive(true);
            exitButton.SetActive(false);
            storeButton.SetActive(false);
        }

        if(later) laterButton.gameObject.SetActive(true);
        else laterButton.gameObject.SetActive(false);

    }

}
