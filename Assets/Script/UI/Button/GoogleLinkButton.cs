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


public class GoogleLinkButton : ButtonAnimation
{
    
    [SerializeField]
    private GameObject gameUI;
    
    private void Start()
    {
        base.Start();

        #if UNITY_IOS
            this.gameObject.SetActive(false);
        
        #elif UNITY_EDITOR
            this.gameObject.SetActive(false);
        
        #elif UNITY_ANDROID
            gameUI = Global.controller.gameObject;

        #endif
       
    }

    
    void OnGUI(){
        base.OnGUI();

        if(!Global.data.guest) Destroy(gameObject);
    }

    
    public override void Execute()
    {
        
        #if UNITY_ANDROID
            if (!Social.localUser.authenticated)
            {
                Social.localUser.Authenticate((bool success) =>
                {
                    if (success)
                    {
                        var serverAuthCode = PlayGamesPlatform.Instance.GetServerAuthCode();

                        LinkGoogleAccountRequest request = new LinkGoogleAccountRequest()
                        {
                            ForceLink = false,
                            ServerAuthCode = serverAuthCode
                        };

                        PlayFabClientAPI.LinkGoogleAccount(request, result =>
                        {
                            this.gameUI.GetComponent<Controller>().SmallNotice("Link Google Account Success",true);

                            
                        }, error =>
                        {
                            this.gameUI.GetComponent<Controller>().SmallNotice(error.GenerateErrorReport(),true);
                        });
                    }
                    else
                    {
                        this.gameUI.GetComponent<Controller>().SmallNotice("Link Google Account Fail",true);
                        
                    }
                });
            }
            else
            {
                this.gameUI.GetComponent<Controller>().SmallNotice("Link Google Account Fail",true);
            }
        #else
        #endif
        
    }

}
