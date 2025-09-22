using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class PurchaseButton : ButtonAnimation
{
    [SerializeField]
    private string itemId;

    [SerializeField]
    private string checkItemId;

    [SerializeField]
    private Stuff checkStuff;

    [SerializeField]
    private Transform productList;

    
    [SerializeField]
    private LocalizeStringEvent price,name,limitText,timerText;

    [SerializeField]
    private GameObject cover;

    [SerializeField]
    private Image image;

    private CatalogItem catalogItem;

    private string type;


    [System.Serializable]
    private class Product{
        public string type;
        public int value;
        public int count;
    }
    
   
    private void Start()
    {
        base.Start();

        if(!Global.data.GetCatalog().ContainsKey(this.itemId)){
            Destroy(this.gameObject);//카탈로그에 없는 상품은 삭제
            return;
        }
        this.catalogItem = Global.data.GetCatalog()[this.itemId];
        this.type = this.catalogItem.ItemClass;

        List<Product> products = JsonUtility.FromJson<Serialization<Product>>(this.catalogItem.CustomData).ToList();

        
        foreach(Product product in products){
            StuffButton stuff = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, this.productList).GetComponent<StuffButton>();

        
            stuff.stuff.type = product.type;
            stuff.stuff.value = product.value;
            stuff.stuff.count = product.count;
            stuff.JustView = true;
            stuff.BoxSize = 120f;
            
        }

        name.StringReference.SetReference("Product", this.itemId);
        name.RefreshString();

        if(this.type=="rm"){
            if(this.catalogItem.Tags.Count > 0){
                price.StringReference.SetReference("ProductPrice", this.catalogItem.Tags[0]);
                price.RefreshString();
            }
        }
        else{
            int _price = int.Parse(this.catalogItem.Tags[0]);

            price.StringReference.Arguments = new[]{new {value=(_price).ToString("#,#0")}};
            price.StringReference.SetReference("UI_String", this.type+"_price");
            price.RefreshString();
        }
        
    }

    public void Refresh(){
        if(Global.data.shop.ContainsKey(itemId)){
            int buyCount = Global.data.shop[itemId];
            int limitCount = int.Parse(Global.data.GetCatalog()[itemId].Tags[1]);
            int period = int.Parse(Global.data.GetCatalog()[itemId].Tags[2]);
            int timeout = int.Parse(Global.data.GetCatalog()[itemId].Tags[3]);

            if(limitText.gameObject.activeSelf == false)
                limitText.gameObject.SetActive(true);

            if(buyCount < limitCount)
            {
                
                string lim = "("+buyCount+"/"+limitCount+")";
                
                if(cover.activeSelf) cover.SetActive(false);
                
                if(period != 0){
                    limitText.StringReference.Arguments = new[]{new {day=period,limit=lim}};
                    limitText.StringReference.SetReference("UI_String", "for_days");
                    limitText.RefreshString();
                }
                else{
                    limitText.StringReference.Arguments = new[]{new {limit=lim}};
                    limitText.StringReference.SetReference("UI_String", "for_id");
                    limitText.RefreshString();
                }


                if(this.checkItemId != ""){
                    if(Global.data.shop.ContainsKey(this.checkItemId)){
                        if(Global.data.shop[this.checkItemId]>0)
                        {
                            if(!cover.activeSelf) cover.SetActive(true);

                            if(timerText.gameObject.activeSelf)
                                timerText.gameObject.SetActive(false);

                            limitText.StringReference.SetReference("UI_String", "purchase_end");
                            limitText.RefreshString();
                        }
                    }
                }

                if(this.checkStuff != null){
                    if(this.checkStuff.type=="skin"){
                        if(Global.data.skin[this.checkStuff.value].count>0)
                        {
                            if(!cover.activeSelf) cover.SetActive(true);

                            if(timerText.gameObject.activeSelf)
                                timerText.gameObject.SetActive(false);

                            limitText.StringReference.SetReference("UI_String", "purchase_end");
                            limitText.RefreshString();
                        }
                    }
                }
                
            }
            else{
                
                if(!cover.activeSelf) cover.SetActive(true);

                if(period != 0){
                    int diff = period;
                    int remain = Global.data.shop["refTime"+period] + diff - Calc.GetDays(Global.data.Daily());
                    if(remain<0) remain = 0;

                    int day = remain-1;
                    int hour = 23 - Global.data.GetHour();
                    int min = 59 - Global.data.GetMin();
                    int sec = 59 - Global.data.GetSec();

                    limitText.StringReference.Arguments = new[]{new {day=day,time=hour.ToString("D2")+":"+min.ToString("D2")+":"+sec.ToString("D2")}};
                    limitText.StringReference.SetReference("UI_String", "remain_rebuy");
                    limitText.RefreshString();
                }
                else{
                    
                    if(timerText.gameObject.activeSelf)
                        timerText.gameObject.SetActive(false);
                    limitText.StringReference.SetReference("UI_String", "purchase_end");
                    limitText.RefreshString();

                }
            }

            if(!cover.activeSelf){
                if(timeout != 0){
                    int remain = (timeout*86400) - (Global.data.Timestamp() - Global.data.shop["createdTime"]);
                    if(remain<=0){

                        if(!cover.activeSelf) cover.SetActive(true);
                        if(timerText.gameObject.activeSelf)
                            timerText.gameObject.SetActive(false);

                        limitText.StringReference.SetReference("UI_String", "purchase_close");
                        limitText.RefreshString();

                    }
                    else{

                        if(cover.activeSelf) cover.SetActive(false);

                        if(!timerText.gameObject.activeSelf)
                            timerText.gameObject.SetActive(true);


                        int day = Mathf.FloorToInt(remain / 86400);
                        int hour = Mathf.FloorToInt((remain % 86400) / 3600);
                        int min = Mathf.FloorToInt(((remain % 86400) % 3600) / 60);
                        int sec = Mathf.FloorToInt(((remain % 86400) % 3600) % 60);

                        timerText.StringReference.Arguments = new[]{new {day=day,time=hour.ToString("D2")+":"+min.ToString("D2")+":"+sec.ToString("D2")}};
                        timerText.StringReference.SetReference("UI_String", "remain_timeout");
                        timerText.RefreshString();
                    }
                }
            }
        }

        if(this.type=="ad"){
            if(Global.data.wealth.adoff>0){
                price.StringReference.SetReference("UI_String", "free");
                price.RefreshString();
            }
            else{
                price.StringReference.SetReference("UI_String", "ad_button");
                price.RefreshString();
            }
        }
    }
 
    void OnGUI(){
        base.OnGUI();

        this.Refresh();
    }

    public override void Execute()
    {

       if(!cover.activeSelf){

            if(this.type=="rm"){
                Transform t = Global.controller.CurrentWindow().transform;

                GameObject p = Instantiate(Global.controller.prefabList["ProductPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
                p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                ProductPopup popup = p.GetComponent<ProductPopup>();
                popup.ItemId = itemId;
                popup.Icon.sprite = image.sprite;
            }
            else if(this.type=="ad"){
                if(Global.data.wealth.adoff>0){
                    Transform t = Global.controller.CurrentWindow().transform;

                    GameObject p = Instantiate(Global.controller.prefabList["BuyPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
                    p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                    BuyPopup popup = p.GetComponent<BuyPopup>();
                    popup.ItemId = itemId;
                }
                else{
                    Global.googleAds.ShowRewardedAd((reward)=>{
                        Global.data.PlayerGetProduct(this.itemId);
                        Global.data.ProcessShopCount(this.itemId);
                        Global.data.SaveDicAdd("wealth",true);
                    });
                }
            }
            else{
                Transform t = Global.controller.CurrentWindow().transform;

                GameObject p = Instantiate(Global.controller.prefabList["BuyPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
                p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                BuyPopup popup = p.GetComponent<BuyPopup>();
                popup.ItemId = itemId;
            }

            
       }
        
        
    }

    public override void ExecuteEnd(){
        
    }
}
