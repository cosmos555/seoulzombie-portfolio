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

public class DefenceMissionInfo : ScreenPopup
{
    private int wave = -1;
    [SerializeField]
    private LocalizeStringEvent nlevel;

    [SerializeField]
    private SweepButton sweepButton;
  
    void Start()
    {

    }
  
    void OnGUI()
    {
        if(Global.data.wealth.defence_wave != wave){
            wave = Global.data.wealth.defence_wave;
            if(wave!=0){
                nlevel.StringReference.Arguments = new[]{new {wave=wave}};
                nlevel.StringReference.SetReference("UI_String", "n_wave");
                sweepButton.Lock(false);
                sweepButton.Level = wave;
            }
            else{
                nlevel.StringReference.SetReference("UI_String", "no_record");
                sweepButton.Lock(true);
            }

            nlevel.RefreshString();
        }
        
    }

}
