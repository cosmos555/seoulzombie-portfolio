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

public class MineMissionInfo : ScreenPopup
{
    private int mineGold = -1;
    [SerializeField]
    private LocalizeStringEvent nlevel;

    [SerializeField]
    private SweepButton sweepButton;
  
    void Start()
    {

    }
  
    void OnGUI()
    {
        if(Global.data.wealth.mine_gold != mineGold){
            mineGold = Global.data.wealth.mine_gold;
            if(mineGold!=0){
                nlevel.StringReference.Arguments = new[]{new {value=mineGold.ToString("#,#0")}};
                nlevel.StringReference.SetReference("UI_String", "n_gold");
                sweepButton.Lock(false);
                sweepButton.Level = mineGold;
            }
            else{
                nlevel.StringReference.SetReference("UI_String", "no_record");
                sweepButton.Lock(true);
            }

            nlevel.RefreshString();
        }
        
    }

}
