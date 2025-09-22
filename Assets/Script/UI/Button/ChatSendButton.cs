using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab;
using PlayFab.ClientModels;

public class ChatSendButton : ButtonAnimation
{
    private string guestId;
    [SerializeField]
    private InputField text;

    
    private void Start()
    {
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {
        string msg = text.text;
        text.text = "";

        if(msg.Length==0) return;
        
        msg = Global.info.SwearFilter(msg);
            
        string name = Global.data.nickname;

        string rank = "-";
        if(Global.data.myRank>0 && Global.data.myRank<=9999) rank = Global.data.myRank.ToString();

        Equip vEquip = Calc.GetVEquip(Global.data.equip,Global.data.equipSkin);
        string content = name + "_" + rank + "_" + msg + "_" + JsonUtility.ToJson(vEquip);
       
        Global.chat.chatClient.PublishMessage("all", content);
        
    }

}
