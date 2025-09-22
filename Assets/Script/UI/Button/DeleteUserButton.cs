using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using PlayFab.ProfilesModels;

public class DeleteUserButton : ButtonAnimation
{

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        ConfirmPopup confirm = Global.controller.Confirm("isDeleteUser");
        confirm.Callback = ()=>{
            PlayerPrefs.DeleteAll();
            #if UNITY_EDITOR
                Global.controller.NoticeAndExit("deleteUser");
            #elif UNITY_ANDROID
                UnlinkGoogleAccountRequest request = new UnlinkGoogleAccountRequest(){};

                PlayFabClientAPI.UnlinkGoogleAccount(request, result =>
                {
                    Global.controller.NoticeAndExit("deleteUser");
                }, error =>
                {
                    Global.controller.SmallNotice(error.GenerateErrorReport(),true);
                });
            #elif UNITY_IOS
                UnlinkGameCenterAccountRequest request = new UnlinkGameCenterAccountRequest(){};

                PlayFabClientAPI.UnlinkGameCenterAccount(request, result =>
                {
                    Global.controller.NoticeAndExit("deleteUser");
                }, error =>
                {
                    Global.controller.SmallNotice(error.GenerateErrorReport(),true);
                });
            #endif
        };
        
    }

}
