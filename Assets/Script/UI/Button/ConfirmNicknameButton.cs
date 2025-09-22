using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.IO;
using System.Text.RegularExpressions;

public class ConfirmNicknameButton : ButtonAnimation
{
    [SerializeField]
    private GameObject popup;
    [SerializeField]
    private Text text;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {

        if(Global.data.wealth.cNick<=0) return;

        if(text.text.Length>10){
            popup.GetComponent<SetNicknamePopup>().ErrorMessage = "too_long_for_nickname";
            return;
        }


        string Check = Regex.Replace(text.text, @"[^a-zA-Z0-9가-힣]", "", RegexOptions.Singleline);
        Check = Regex.Replace(text.text, @"[^\w\.@-]", "", RegexOptions.Singleline);
        if(text.text.Equals(Check) == false)
        {
            popup.GetComponent<SetNicknamePopup>().ErrorMessage = "sp_char_unavailable";
            return;
        }

        if(Global.info.SwearFilterNickname(text.text) == false){
            popup.GetComponent<SetNicknamePopup>().ErrorMessage = "itsswear";
            return;
        }

        
        this.popup.SetActive(false);
        Global.data.SetNickName(text.text);
    }
}
