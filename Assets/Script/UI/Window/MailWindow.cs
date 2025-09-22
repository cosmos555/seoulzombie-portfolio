using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class MailWindow : MonoBehaviour
{
    bool active = true;
    
    [SerializeField]
    private GameObject rowPrefab, view, empty;

    private List<ReceiveMailButton> buttons = new List<ReceiveMailButton>();


    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void OnGUI()
    {
        //     //Calc.Log("rankwindow active");


    }

    void OnEnable(){
        this.Refresh();
    }

    public void ReceiveAll(){
        bool warn = false;
        foreach(var button in buttons){
            if(button != null){
                if(button.product){
                    warn = true;
                }
                else{
                    button.Execute();
                }
            }
        }
        if(warn)
        {
            Global.controller.SmallNotice("product_not_receiveall");
        }
    }

    public void RefreshEmpty(){
        int count = 0;
        foreach(var button in buttons){
            if(button != null) count++;
        }
        if(count<=1)
            this.empty.SetActive(true);
        else
            this.empty.SetActive(false);
    }


    void Refresh(){
        
        //다 지우고 다시 그리기
        foreach(Transform child in this.view.transform)
            Destroy(child.gameObject);
        
        buttons.Clear();

        PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest()
        , result =>
        {
            int cnt =0;
            foreach(var item in result.Inventory){
                
                MailRow mail = Instantiate(this.rowPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.view.transform).GetComponent<MailRow>();


                mail.itemInstance = item;
                mail.Window = this;
                
                buttons.Add(mail.ReceiveButton);
                
                cnt++;
                
            }
            if(cnt==0)
                this.empty.SetActive(true);
            else
                this.empty.SetActive(false);
            
        }, error=>{
    
        });
    }

}
