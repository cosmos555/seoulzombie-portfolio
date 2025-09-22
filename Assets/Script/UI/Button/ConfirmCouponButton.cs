using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.IO;
using System.Text.RegularExpressions;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using Newtonsoft.Json;

public class ConfirmCouponButton : ButtonAnimation
{
    [SerializeField]
    private GameObject popup;
    [SerializeField]
    private Text text;
    [SerializeField]
    private InputField inputField;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }
    
    void UseRealCoupon(string coupon){
        
        PlayFabClientAPI.RedeemCoupon(new RedeemCouponRequest{
            CouponCode = coupon
        }, result =>{

            this.popup.SetActive(false);
            Global.controller.SetBulb("Mail",true);
        
            Global.controller.SmallNotice("coupon_complete");

        }, error => {
            if(error.Error == PlayFabErrorCode.CouponAlreadyRedeemed){
                popup.GetComponent<CouponPopup>().ErrorMessage = "coupon_already_used";
            }
            else{
                popup.GetComponent<CouponPopup>().ErrorMessage = "unavailable_coupon";
            }
        });
    }

    public override void Execute()
    {
 

        string Check = Regex.Replace(text.text, @"[^a-zA-Z0-9가-힣]", "", RegexOptions.Singleline);
        Check = Regex.Replace(text.text, @"[^\w\.@-]", "", RegexOptions.Singleline);
        if(text.text.Equals(Check) == false)
        {
            popup.GetComponent<CouponPopup>().ErrorMessage = "sp_char_unavailable";
            return;
        }

        popup.GetComponent<CouponPopup>().ErrorMessage = "none";

        string coupon = text.text;
        inputField.text = "";


        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(),
            result => {
                if(result.Data == null || !result.Data.ContainsKey(coupon)) UseRealCoupon(coupon);
                else {
                    if(coupon!="open"&&coupon!="version"){
                        if(!Global.data.shop.ContainsKey(coupon))
                        {
                            List<Stuff> rewardList = JsonConvert.DeserializeObject<List<Stuff>>(result.Data[coupon]);
                            

                            Global.data.PlayerGetStuffs(rewardList);

                            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
                            popup.GetComponent<LightRewardPopup>().Rewards = rewardList;

                            Global.data.shop.Add(coupon,1);
                            Global.data.SaveDicAdd("shop",true);

                            if(Global.data.inEditor)
                                Global.data.shop.SyncInspectorFromDictionary();
                            

                            this.popup.SetActive(false);
                        }
                        else{
                            popup.GetComponent<CouponPopup>().ErrorMessage = "coupon_already_used";
                        }
                        
                        
                    }
                    else UseRealCoupon(coupon);
                }
            },
            error => {
            }
        );

    }
}
