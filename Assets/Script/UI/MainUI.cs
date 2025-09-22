using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#if UNITY_IOS
using UnityEngine.iOS;
using UnityEngine.SocialPlatforms.GameCenter;
#endif

public class MainUI : MonoBehaviour
{
    [SerializeField]
    private Controller controller;
    // Start is called before the first frame update
    private void Start()
    {
        Global.controller = controller;
        Global.soundManager.On = true;


        #if UNITY_EDITOR
        #elif UNITY_IOS

        #elif UNITY_ANDROID
            PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder()
            .AddOauthScope("profile")
            .RequestServerAuthCode(false)
            .Build();

            PlayGamesPlatform.InitializeInstance(config);
            PlayGamesPlatform.DebugLogEnabled = true;
            PlayGamesPlatform.Activate();
            Debug.unityLogger.logEnabled = false;
            Global.data.inEditor = false;
        #endif

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
