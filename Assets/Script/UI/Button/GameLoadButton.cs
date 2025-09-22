using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using PlayFab.ProfilesModels;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

#if UNITY_IOS
using UnityEngine.iOS;
#endif
using UnityEngine.SocialPlatforms;
#if UNITY_IOS
using UnityEngine.SocialPlatforms.GameCenter;
#endif


//레거시 코드
public class GameLoadButton : ButtonAnimation
{
    private string guestId;

    //0 게스트, 1 구글 로그인, 2 구글 강제 링크
    private int socialState = 0;


    [SerializeField]
    private GameObject loadWindow;
    [SerializeField]
    private GameObject updatePopup, loginButtons;
    [SerializeField]
    private NoticePopupInLoad noticePopup;


    [SerializeField]
    private Text text;

    private void Start()
    {
        base.Start();

        string dt = System.DateTime.Now.ToString("yyyyMMddhhmmss")+""+System.DateTime.UtcNow.Millisecond.ToString();
        this.guestId = PlayerPrefs.GetString("GuestId","guest"+dt);

        this.socialState = PlayerPrefs.GetInt("SocialState",0);
        text.text = "SocialState : "+this.socialState;

    }
 
    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {
        
        this.loadWindow.SetActive(true);

        if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId)){
            /*
            Please change the titleId below to your own titleId from PlayFab Game Manager.
            If you have already set the value in the Editor Extensions, this can be skipped.
            */
            PlayFabSettings.staticSettings.TitleId = "A7DCA";
        }

        if(this.socialState == 1){ //바로 로그인
            #if UNITY_ANDROID
                this.GoogleLogin();
            #elif UNITY_IOS
                this.AppleLogin();
            #endif
        }
        else{ //게스트 후 로그인
            var request = new LoginWithCustomIDRequest { CustomId = guestId, CreateAccount = true, InfoRequestParameters = new GetPlayerCombinedInfoRequestParams { GetPlayerProfile = true }};
            PlayFabClientAPI.LoginWithCustomID(request, 
            result => {
                PlayerPrefs.SetString("GuestId", this.guestId);
                PlayerPrefs.Save();
                OnLoginSuccess(result); 
            }, OnLoginFailure);
        }
    }

    private void AppleLogin(){
        #if UNITY_IOS
        if (!Social.localUser.authenticated)
        {
            Social.localUser.Authenticate((bool success) =>
            {
                if(success){
                    var gameCenterID = Social.localUser.id; 
                    PlayFabClientAPI.LoginWithGameCenter(new LoginWithGameCenterRequest()
                    {
                        TitleId = PlayFabSettings.TitleId,
                        PlayerId = gameCenterID,
                        InfoRequestParameters = new GetPlayerCombinedInfoRequestParams { GetPlayerProfile = true }
                    },
                    result =>
                    {
                        OnLoginSuccess(result);
                        Global.data.guest = false;
                    },
                    error =>
                    {
                        this.noticePopup.Appear();
                        this.noticePopup.Set(error.GenerateErrorReport()+"("+error.Error+")",true,true);
                    });
                
                }
                else
                {
                    this.noticePopup.Appear();
                    this.noticePopup.Set("Authenticate Not Success",true,true); 
                }
            });
        }
        else
        {
            this.noticePopup.Appear();
            this.noticePopup.Set("not authenticated",true,true);
        }
        #endif
    }


    private void GoogleLogin(){
        #if UNITY_ANDROID
        if (!Social.localUser.authenticated)
        {
            Social.localUser.Authenticate((bool success) =>
            {
                if(success){
                    var serverAuthCode = PlayGamesPlatform.Instance.GetServerAuthCode();
                    PlayFabClientAPI.LoginWithGoogleAccount(new LoginWithGoogleAccountRequest()
                    {
                        TitleId = PlayFabSettings.TitleId,
                        ServerAuthCode = serverAuthCode,
                        InfoRequestParameters = new GetPlayerCombinedInfoRequestParams { GetPlayerProfile = true }
                    },
                    result =>
                    {
                        OnLoginSuccess(result);
                        Global.data.guest = false;
                    },
                    error =>
                    {
                        this.noticePopup.Appear();
                        this.noticePopup.Set(error.GenerateErrorReport()+"("+error.Error+")",true,true);
                    });
                
                }
                else
                {
                    this.noticePopup.Appear();
                    this.noticePopup.Set("Authenticate Not Success",true,true);    
                }
            });
        }
        else
        {
            this.noticePopup.Appear();
            this.noticePopup.Set("not authenticated",true,true);
        }
        #endif
    }

    private void OnLoginSuccess(LoginResult result)
    {
        string id = result.PlayFabId;
        Global.data.SetId(id);


        if(result.InfoResultPayload.PlayerProfile != null) Global.data.nickname = result.InfoResultPayload.PlayerProfile.DisplayName;
        
        
        if(this.socialState == 1){
            Global.data.GetData();
        }
        else{
            this.loadWindow.SetActive(false);
            this.gameObject.SetActive(false);
            this.loginButtons.SetActive(true);
        }

    }

    private void OnLoginFailure(PlayFabError error)
    {
        if(error.Error == PlayFabErrorCode.AccountBanned){
            
            this.noticePopup.Appear();
            this.noticePopup.Set("banned",true);
        }
    }
}
