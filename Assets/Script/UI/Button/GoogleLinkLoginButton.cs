using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab;
using PlayFab.ClientModels;
using GooglePlayGames;
using GooglePlayGames.BasicApi;


public class GoogleLinkLoginButton : ButtonAnimation
{
    
    [SerializeField]
    private Popup popup;

    [SerializeField]
    private NoticePopupInLoad noticePopup;
    [SerializeField]
    private GameObject loadWindow;

    [SerializeField]
    private int type = 1;
    
    private void Start()
    {
        base.Start();

      
    }

   
    void OnGUI(){
        base.OnGUI();
    }


    public override void Execute()
    {
        if(popup!=null) popup.Quit();

        PlayerPrefs.SetInt("SocialState", type);
        PlayerPrefs.Save();

        this.noticePopup.Appear();
        this.noticePopup.Set("restart_game_for_social_link", true, false);

        
    }

}
