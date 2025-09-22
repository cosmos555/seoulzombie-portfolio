using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS
using UnityEngine.iOS;
#endif
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms;
#if UNITY_IOS
using UnityEngine.SocialPlatforms.GameCenter;
#endif
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using PlayFab.ProfilesModels;


public class AppleLoginButton : ButtonAnimation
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

    void Start()
    {
        base.Start();

        #if UNITY_EDITOR
        #elif UNITY_IOS
            this.gameObject.SetActive(true);
        #elif UNITY_ANDROID
            this.gameObject.SetActive(false);
        #endif
    }

    void OnGUI(){
        base.OnGUI();

    }

    public override void Execute()
    {
        this.loadWindow.SetActive(true);
        #if UNITY_IOS
            if (!Social.localUser.authenticated)
            {    
                Social.localUser.Authenticate((bool success) =>
                {
                    
                    if (success)
                    {
                        var gameCenterID = Social.localUser.id; 


                        bool forceLink = false;
                        int socialState = PlayerPrefs.GetInt("SocialState",0);
                        if(socialState == 2)
                            forceLink = true;   //강제로 링크

                        LinkGameCenterAccountRequest request = new LinkGameCenterAccountRequest()
                        {
                            GameCenterId = gameCenterID, //Link Game Center Account <req>
                            ForceLink = forceLink
                        };

                        PlayFabClientAPI.LinkGameCenterAccount(request, result =>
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
                        this.noticePopup.Set("Link Apple(IOS) Account Fail",true,true);    
                    }
                });
            }
            else
            {
                this.loadWindow.SetActive(false);
                this.noticePopup.Appear();
                this.noticePopup.Set("Link Apple Account Fail",true,true);
            }
        #else
        #endif
    }

    private void AppleLogin(){
        #if UNITY_IOS
        if (!Social.localUser.authenticated)
        {
            Social.localUser.Authenticate((bool success) =>
            {
                if(success){
                    PlayFabClientAPI.LoginWithGameCenter(new LoginWithGameCenterRequest()
                    {
                        TitleId = PlayFabSettings.TitleId,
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
