using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class ProductPopup : Popup
{


    [SerializeField]
    private Image icon;
    public Image Icon{
        get{return icon;}
        set{icon = value;}
    }

    [SerializeField]
    private LocalizeStringEvent name,price,limitText,timerText;

    [SerializeField]
    private Transform content;

    [SerializeField]
    private SimpleEventButton purchaseButton;

    [SerializeField]
    private QuitPopupButton quitButton;

    private CatalogItem catalogItem;


    private string itemId;
    public string ItemId{
        get{return itemId;}
        set{itemId = value;}
    }

    [System.Serializable]
    private class Product{
        public string type;
        public int value;
        public int count;
    }

    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        catalogItem = Global.data.GetCatalog()[this.itemId];
        

        purchaseButton.callback = () => {
            Global.data.BuyProductID(itemId);
            this.quitButton.Execute();
        };
        
        this.Refresh();
        
    }

    public void RefreshTimer(){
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
            }
            else{
                

                if(period != 0){
                    // //Calc.Log((Global.data.shop["refTime"+period] + diff)+" "+Global.data.Timestamp()+" "+remain);
                    // // DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    // // origin.AddSeconds(remain);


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

            if(timeout != 0){
                int remain = (timeout*86400) - (Global.data.Timestamp() - Global.data.shop["createdTime"]);
                if(remain<=0){

                    if(timerText.gameObject.activeSelf)
                        timerText.gameObject.SetActive(false);

                    limitText.StringReference.SetReference("UI_String", "purchase_close");
                    limitText.RefreshString();

                }
                else{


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

    public void Refresh(){
        

        List<Product> products = JsonUtility.FromJson<Serialization<Product>>(catalogItem.CustomData).ToList();

        foreach(Product product in products){
            StuffButton stuff = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, this.content).GetComponent<StuffButton>();

        
            stuff.stuff.type = product.type;
            stuff.stuff.value = product.value;
            stuff.stuff.count = product.count;
            stuff.JustView = true;
            
        }


        this.name.StringReference.SetReference("Product", this.itemId);
        this.name.RefreshString();

        icon.SetNativeSize();


        if(catalogItem.Tags.Count > 0){
            price.StringReference.SetReference("ProductPrice", catalogItem.Tags[0]);
            price.RefreshString();
        }


    }

    // Update is called once per frame
    void OnGUI()
    {
       this.RefreshTimer();
        
    }

    
}
