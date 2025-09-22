using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class ReceiveMailButton : ButtonAnimation
{
    
    private string itemInstanceId;
    public string ItemInstanceId{
        get{return this.itemInstanceId;}
        set{this.itemInstanceId = value;}
    }

    private GameObject row;
    public GameObject Row{
        get{return this.row;}
        set{this.row = value;}
    }

    private List<Stuff> rewardList;
    public List<Stuff> RewardList{
        get{return this.rewardList;}
        set{this.rewardList = value;}
    }

    private MailWindow window;
    public MailWindow Window{
        get{return window;}
        set{window = value;}
    }

    public bool product = false;

    

    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    void Receive(){
        PlayFabClientAPI.ConsumeItem(new ConsumeItemRequest(){
            ItemInstanceId = this.itemInstanceId,
            ConsumeCount = 1
        }, result =>
        {


            Global.data.PlayerGetStuffs(rewardList);

            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
            popup.GetComponent<LightRewardPopup>().Rewards = rewardList;

            Destroy(this.row);

            this.window.RefreshEmpty();
        }, error =>
        {
        });
    }

    public override void Execute()
    {
        if(product){
            ConfirmPopup confirmPopup = Global.controller.Confirm("refund_explain");
            confirmPopup.Callback = ()=>{
                Receive();
            };
        }
        else{
            Receive();
        }
        

    }
}
