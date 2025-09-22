using GooglePlayGames;
using GooglePlayGames.BasicApi;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using PlayFab.ProfilesModels;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EntityKey = PlayFab.ProfilesModels.EntityKey;
using UnityEngine;
using UnityEngine.UI;


public class GoogleLoginButton : ButtonAnimation
{
    
    
    [SerializeField]
    private GameObject loadWindow;
    [SerializeField]
    private GameObject updatePopup;
    [SerializeField]
    private NoticePopupInLoad noticePopup;
    [SerializeField]
    private Popup linkAndLoginPopup;


    [SerializeField]
    private Text text;

    private void Start()
    {
        base.Start();

        #if UNITY_EDITOR
        #elif UNITY_IOS
            this.gameObject.SetActive(false);
        #elif UNITY_ANDROID
            this.gameObject.SetActive(true);
        #endif
        
    }


    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {

        this.loadWindow.SetActive(true);

        #if UNITY_ANDROID
            if (!Social.localUser.authenticated)
            {
                Social.localUser.Authenticate((bool success) =>
                {
                    if (success)
                    {
                        var serverAuthCode = PlayGamesPlatform.Instance.GetServerAuthCode();

                        bool forceLink = false;
                        int socialState = PlayerPrefs.GetInt("SocialState",0);
                        if(socialState == 2)
                            forceLink = true;   //강제로 링크

                        LinkGoogleAccountRequest request = new LinkGoogleAccountRequest()
                        {
                            ForceLink = forceLink,
                            ServerAuthCode = serverAuthCode
                        };

                        PlayFabClientAPI.LinkGoogleAccount(request, result =>
                        {
                            
                            PlayerPrefs.SetInt("SocialState", 1);
                            PlayerPrefs.Save();

                            Global.data.guest = false;
                            Global.data.GetData();
                            
                        }, error =>
                        {
                            text.text = "ForceLink : "+forceLink+" "+socialState;
                            
                            this.loadWindow.SetActive(false);

                            if(error.Error==PlayFabErrorCode.LinkedAccountAlreadyClaimed)//이미 있는 경우
                            {
                                
                                this.linkAndLoginPopup.Appear();
                            }
                            else{
                                this.noticePopup.Appear();
                                this.noticePopup.Set(error.GenerateErrorReport(),true,true);
                            }
                            
                        });
                    }
                    else
                    {
                        this.loadWindow.SetActive(false);
                        this.noticePopup.Appear();
                        this.noticePopup.Set("Link Google Account Fail",true,true);
                        
                        
                    }
                });
            }
            else
            {
                this.loadWindow.SetActive(false);
                this.noticePopup.Appear();
                this.noticePopup.Set("Link Google Account Fail",true,true);
            }
        #else
        #endif


        // #if UNITY_ANDROID

                        
        //             else
        //                 //this.gameUI.GetComponent<Controller>().SmallNotice("Link Google Account Fail",true);

                        
        //     else
        //         //this.gameUI.GetComponent<Controller>().SmallNotice("Link Google Account Fail",true);

        // #else
        //     //JustGuestLogin();
        // #endif


        // #if UNITY_ANDROID


        //         else

        // #else
        // #endif
        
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
                        this.loadWindow.SetActive(false);
                        this.noticePopup.Appear();
                        this.noticePopup.Set(error.GenerateErrorReport()+"("+error.Error+")",true,true);
                    });
                
                }
                else
                {
                    this.loadWindow.SetActive(false);
                    this.noticePopup.Appear();
                    this.noticePopup.Set("Authenticate Not Success",true,true);
                    
                    
                }
                

            });
        }
        else
        {
            this.loadWindow.SetActive(false);
            this.noticePopup.Appear();
            this.noticePopup.Set("not authenticated",true,true);
        }
           
        
        #else
        #endif
    }

    private void OnLoginSuccess(LoginResult result)
    {
        string id = result.PlayFabId;
        
        Global.data.SetId(id);


        if(result.InfoResultPayload.PlayerProfile != null) Global.data.nickname = result.InfoResultPayload.PlayerProfile.DisplayName;

        
        Global.data.GetData();


        // // if(result.NewlyCreated){
        // //     nicknamePopup.SetActive(true);
        // // }
        // // else 
    }
}
