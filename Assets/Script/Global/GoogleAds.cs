using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class GoogleAds : MonoBehaviour
{
    // These ad units are configured to always serve test ads.
    #if UNITY_ANDROID
    private string _adUnitId = "ca-app-pub-7759742070728164/3371856140";
    #elif UNITY_IOS || UNITY_IPHONE
    private string _adUnitId = "ca-app-pub-7759742070728164/9355606721";
    #else
    private string _adUnitId = "unused";
    #endif

    private RewardedAd _rewardedAd;

    public delegate void func(Reward reward);


    // Start is called before the first frame update
    void Start()
    {
        
        Global.googleAds = this;
        //더미 소환
        // Initialize the Google Mobile Ads SDK..
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            // This callback is called once the MobileAds SDK is initialized.
            this.LoadRewardedAd();
        });
    }


    /// <summary>
    /// Loads the rewarded ad.
    /// </summary>
    public void LoadRewardedAd()
    {
        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }


        // create our request used to load the ad.
        var adRequest = new AdRequest();

        // send the request to load the ad.
        RewardedAd.Load(_adUnitId, adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
                // if error is not null, the load request failed.
                if (error != null || ad == null)
                {
                    return;
                }

                
                this.RegisterReloadHandler(ad);

                _rewardedAd = ad;
            });
    }

    public void ShowRewardedAd(func call = null)
    {
        const string rewardMsg =
            "Rewarded ad rewarded the user. Type: {0}, amount: {1}.";

        if(Global.data.wealth.adoff>=1){
            if(call != null)
                call(null);
            return;
        }
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show((Reward reward) =>
            {
                // 사용자 보상 지급 예정

                StartCoroutine(RewardCallback(call));
            });
        }
        else{
            Global.controller.SmallNotice("ad_not_ready");
            if(_rewardedAd==null) LoadRewardedAd();
        }
    }

    IEnumerator RewardCallback(func call = null)
    {
        yield return new WaitForSeconds(0.5f);
        if(call != null)
            call(null);
    }

    private void RegisterReloadHandler(RewardedAd ad)
    {
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += ()=>
        {

            // Reload the ad so that we can show another as soon as possible.
            LoadRewardedAd();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {

            // Reload the ad so that we can show another as soon as possible.
            LoadRewardedAd();
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
