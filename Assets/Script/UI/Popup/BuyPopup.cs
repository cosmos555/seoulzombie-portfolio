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
using Firebase;
using Firebase.Analytics;

public class BuyPopup : Popup
{


    [SerializeField]
    private LocalizeStringEvent name,priceText,limitText;

    [SerializeField]
    private Transform content;

    [SerializeField]
    private SimpleEventButton purchaseButton;

    [SerializeField]
    private QuitPopupButton quitButton;

    private CatalogItem catalogItem;

    [SerializeField]
    private SimpleEventButton plusButton,minusButton,maxButton,minButton;

    [SerializeField]
    private TextMeshProUGUI countText;

    private int count = 1,min=1,max=1,price=0;
    private string type;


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
        this.type = catalogItem.ItemClass;
        this.price = int.Parse(catalogItem.Tags[0]);
        if(this.price==0) this.quitButton.Execute();    //가격이 0이면 뭔가 잘못된거임
        if(Global.data.shop.ContainsKey(itemId)){
            max = int.Parse(Global.data.GetCatalog()[itemId].Tags[1]) - Global.data.shop[itemId];
            if(max>0) count = 1;
            else this.quitButton.Execute();
            countText.text = count.ToString();
        }
        else max = 99;
        
        plusButton.callback = () => {
            if(count < max)
                count++;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
            this.SetPrice();
        };
        minusButton.callback = () => {
            if(count > min)
                count--;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
            this.SetPrice();
        };
        maxButton.callback = () => {
            count = max;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
            this.SetPrice();
        };
        minButton.callback = () => {
            count = min;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
            this.SetPrice();
        };

        purchaseButton.callback = () => {
            bool confirm = false;
            long wealth = 0;
            if(type=="ad"){
                wealth = 999999999;
            }
            else if(type=="dia"){
                wealth = Global.data.wealth.dia;
            }
            else if(type=="gold"){
                wealth = Global.data.wealth.gold;
            }
            else if(type=="mileage"){
                wealth = Global.data.wealth.mileage;
            }
            else if(type=="e1"){
                wealth = Global.data.wealth.e1;
            }
            else if(type=="e2"){
                wealth = Global.data.wealth.e2;
            }
            else if(type=="e3"){
                wealth = Global.data.wealth.e3;
            }
            else if(type=="relic"){
                wealth = Global.data.wealth.relic;
            }
            

            if(wealth >= this.price*count)
                confirm = true;
            else
                Global.controller.SmallNotice("not_enough_"+type);

            if(confirm){

                if(type=="dia"){
                    Global.data.PlayerGetWealth(2,-this.price*count);
                }
                else if(type=="gold"){
                    Global.data.PlayerGetWealth(1,-this.price*count);
                }
                else if(type=="mileage"){
                    Global.data.PlayerGetWealth(6,-this.price*count);
                }
                else if(type=="e1"){
                    Global.data.PlayerGetWealth(60,-this.price*count);
                }
                else if(type=="e2"){
                    Global.data.PlayerGetWealth(61,-this.price*count);
                }
                else if(type=="e3"){
                    Global.data.PlayerGetWealth(62,-this.price*count);
                }
                else if(type=="relic"){
                    Global.data.PlayerGetWealth(81,-this.price*count);
                }

                Global.data.PlayerGetProduct(itemId,count);
                Global.data.ProcessShopCount(this.itemId,count);

                Global.data.SaveDicAdd("wealth",true);
                this.quitButton.Execute();
                FirebaseAnalytics.LogEvent("Buy",
                    new Firebase.Analytics.Parameter("ID", Global.data.PlayfabCharId),
                    new Firebase.Analytics.Parameter("itemId", this.itemId),
                    new Firebase.Analytics.Parameter("Count", count));
            }   
        };

        this.Refresh();
    }

    public void SetPrice(){
        if(type!="ad"){
            priceText.StringReference.Arguments = new[]{new {value=(this.price*count).ToString("#,#0")}};
            priceText.StringReference.SetReference("UI_String", this.type+"_price");
            priceText.RefreshString();
        }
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
                

            //         //Calc.Log((Global.data.shop["refTime"+period] + diff)+" "+Global.data.Timestamp()+" "+remain);
            //         // DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            //         // origin.AddSeconds(remain);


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


        //애드는 무료
        if(type=="ad"){
            priceText.StringReference.SetReference("UI_String", "free");
            priceText.RefreshString();
        }


        this.SetPrice();
        
    }

    // Update is called once per frame
    void OnGUI()
    {
       this.RefreshTimer();
        
    }

    
}
