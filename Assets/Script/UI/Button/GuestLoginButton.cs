using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab;
using PlayFab.ClientModels;


//레거시 코드
public class GuestLoginButton : ButtonAnimation
{
    private string guestId;
    [SerializeField]
    private Text text;
    [SerializeField]
    private GameObject gameUI;
    [SerializeField]
    private GameObject loadWindow;
    [SerializeField]
    private GameObject updatePopup, noticePopup;
    private void Start()
    {
        base.Start();

        string dt = System.DateTime.Now.ToString("yyyyMMddhhmmss")+""+System.DateTime.UtcNow.Millisecond.ToString();
        this.guestId = PlayerPrefs.GetString("GuestId","guest"+dt);

        text.text = this.guestId;

        #if UNITY_EDITOR
        #elif UNITY_IOS
            this.gameObject.SetActive(false);
        #else
            this.gameObject.SetActive(false);
        #endif
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {
        
        /*
        this.loadWindow.SetActive(true);

        if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId)){

            PlayFabSettings.staticSettings.TitleId = "A7DCA";
        }
        var request = new LoginWithCustomIDRequest { CustomId = guestId, CreateAccount = true, InfoRequestParameters = new GetPlayerCombinedInfoRequestParams { GetPlayerProfile = true }};
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);

        */

        this.loadWindow.SetActive(true);
        Global.data.GetData();

        
    }

    private void OnLoginSuccess(LoginResult result)
    {
        string id = result.PlayFabId;
        Global.data.SetId(id);

        PlayerPrefs.SetString("GuestId", this.guestId);
        PlayerPrefs.Save();

        if(result.InfoResultPayload.PlayerProfile != null) Global.data.nickname = result.InfoResultPayload.PlayerProfile.DisplayName;
        
        
        //버전체크 코드!!
        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(),
        result => {
            Global.data.GetData();
        },
        error => {
        }
    );


    }

    private void OnLoginFailure(PlayFabError error)
    {
    }
}
