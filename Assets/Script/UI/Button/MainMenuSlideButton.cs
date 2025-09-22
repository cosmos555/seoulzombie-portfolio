using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;

public class MainMenuSlideButton : ButtonAnimation
{
    [SerializeField]
    private bool open = true;
    [SerializeField]
    private GameObject[] buttons;
    [SerializeField]
    private GameObject icon;
    [SerializeField]
    private LocalizeStringEvent text;

    [SerializeField]
    private GameObject lounge;

    private Locale currentSelectedLocale;

    private void Start()
    {
        base.Start();
        foreach(var button in buttons){
            button.SetActive(open);
        }
        this.currentSelectedLocale = LocalizationSettings.SelectedLocale;
        this.SetLounge();
    }

    void SetLounge(){
        ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
        if(this.currentSelectedLocale == availableLocales.GetLocale("ko")){
            lounge.SetActive(true);
        }
        else{
            lounge.SetActive(false);
        }
    }
 
    void OnGUI(){
        base.OnGUI();

        if(this.currentSelectedLocale != LocalizationSettings.SelectedLocale){
            this.currentSelectedLocale = LocalizationSettings.SelectedLocale;
            this.SetLounge();
        }
    }

    public override void Execute()
    {
        open = !open;
        foreach(var button in buttons){
            if(button != null) button.SetActive(open);
        }

        if(open)
            icon.transform.DORotate(new Vector3(0f,0f,180f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                text.StringReference.SetReference("UI_String", "닫기");
                text.RefreshString();
            });
        else
            icon.transform.DORotate(new Vector3(0f,0f,0f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                text.StringReference.SetReference("UI_String", "spread");
                text.RefreshString();
            });;
        
        
    }

    public override void ExecuteEnd(){
    }
}
