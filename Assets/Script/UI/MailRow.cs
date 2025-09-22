using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System;
using System.Linq;

public class MailRow : MonoBehaviour
{
    [SerializeField]
    private LocalizeStringEvent title,date;

    [SerializeField]
    private Transform content;

    [SerializeField]
    private ReceiveMailButton receiveButton;
    public ReceiveMailButton ReceiveButton{
        get{return receiveButton;}
        set{receiveButton = value;}
    }

    [SerializeField]
    private GameObject productIcon;

    private MailWindow window;
    public MailWindow Window{
        get{return window;}
        set{window = value;}
    }

    public ItemInstance itemInstance;

    //ItemInstanceId
    [System.Serializable]
    private class Product{
        public string type;
        public int value;
        public int count;
    }

    // Start is called before the first frame update
    void Start()
    {
        this.Refresh();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Refresh(){

        receiveButton.ItemInstanceId = itemInstance.ItemInstanceId;
        receiveButton.Row = this.gameObject;
        receiveButton.Window = this.window;


        CatalogItem catalog = Global.data.GetCatalog()[itemInstance.ItemId];

        List<Product> products = JsonUtility.FromJson<Serialization<Product>>(catalog.CustomData).ToList();

        if(catalog.ItemClass == "rm")//구매한 상품인 경우
        {
            productIcon.SetActive(true);
            receiveButton.product = true;
        }

        
        receiveButton.RewardList = new List<Stuff>();
        foreach(Product product in products){
            StuffButton stuff = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, this.content).GetComponent<StuffButton>();

        
            stuff.stuff.type = product.type;
            stuff.stuff.value = product.value;
            stuff.stuff.count = product.count;
            stuff.JustView = true;
            
            receiveButton.RewardList.Add(stuff.stuff);
        }
        

        DateTime dt = Convert.ToDateTime(itemInstance.Expiration.ToString());

        this.date.StringReference.Arguments = new[]{new {value=dt.AddHours(9).ToString()}};
        this.date.StringReference.SetReference("UI_String", "to_date");
        this.date.RefreshString();

        
        title.StringReference.SetReference("Product", itemInstance.ItemId);
        title.RefreshString();
        
    }
}
