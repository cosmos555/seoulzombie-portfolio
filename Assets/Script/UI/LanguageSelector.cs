using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;
using TMPro;


public class LanguageSelector : MonoBehaviour
{

    [SerializeField]
    private TMP_Dropdown dropdown;   

    // Start is called before the first frame update
    void Start()
    {
        Locale currentSelectedLocale = LocalizationSettings.SelectedLocale;
        ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
        if(currentSelectedLocale == availableLocales.GetLocale("en"))
            dropdown.value = 0;
        else if(currentSelectedLocale == availableLocales.GetLocale("es"))
            dropdown.value = 1;
        else if(currentSelectedLocale == availableLocales.GetLocale("zh-hant"))
            dropdown.value = 2;
        else if(currentSelectedLocale == availableLocales.GetLocale("ja"))
            dropdown.value = 3;
        else if(currentSelectedLocale == availableLocales.GetLocale("ko"))
            dropdown.value = 4;

    }

    public void onValueChanged(int value){
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[value];
        Calc.SetLocale();//언어 설정
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
