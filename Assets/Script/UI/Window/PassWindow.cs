using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;


public class PassWindow : Window
{
    [SerializeField]
    private Transform passView,tapView;

    private Dictionary<string, Pass> passList = new Dictionary<string, Pass>();

    [SerializeField]
    LocalizeStringEvent purchaseText,passExplain,passProg;

    [SerializeField]
    SimpleEventButton purchaseButton,receiveAllButton;

    private Dictionary<string,TapButtonInWindow> tapButtonList = new Dictionary<string, TapButtonInWindow>();

    private bool purchase = false , active = false;
    private string itemId = null;
    private int passType = 0;
    
    void Start()
    {
        

        DB_Pass.ForEachEntity(
            entity => 
            {
                GameObject passObject = Instantiate(Global.controller.prefabList["Pass"]);
                passObject.transform.SetParent(this.passView);
                passObject.transform.localScale = new Vector3(1, 1, 1);
                Pass pass = passObject.GetComponent<Pass>();
                pass.DBPass = entity;
                pass.Window = this;
                passList.Add(entity.name, pass);

                GameObject buttonObject = Instantiate(Global.controller.prefabList["PassTapButton"]);
                buttonObject.transform.SetParent(this.tapView);
                buttonObject.transform.localScale = new Vector3(1, 1, 1);
                TapButtonInWindow button = buttonObject.GetComponent<TapButtonInWindow>();
                button.Type = entity.name;
                button.Window = this;


                button.Text.StringReference.Arguments = new[]{new {series=entity.series}};
                button.Text.StringReference.SetReference("UI_String", "pass_"+entity.type);
                button.Text.RefreshString();

                tapButtonList.Add(entity.name,button);
            }
        );
        

        purchaseButton.callback = () => {
            if(!purchase){
                if(itemId!=null){
                    Transform t = Global.controller.CurrentWindow().transform;

                    GameObject p = Instantiate(Global.controller.prefabList["ProductPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
                    p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                    ProductPopup popup = p.GetComponent<ProductPopup>();
                    popup.ItemId = itemId;
                }
            }
            
            
        };

        receiveAllButton.callback = () => {
            if(itemId!=null){
                passList[itemId].ReceiveAll();
            }
        };


        this.TapRefresh();

        
    }

    protected override void TapRefresh(){
        DB_Pass dbpass = null;
        foreach(KeyValuePair<string, Pass> pass in passList){
            if(pass.Key == this.tap){
                pass.Value.gameObject.SetActive(true);
                dbpass = pass.Value.DBPass;
            }
            else{
                pass.Value.gameObject.SetActive(false);
            }
        }

        if(dbpass!=null){
            if(Global.data.wealth[dbpass.wealth] != 0){
                purchaseText.StringReference.SetReference("UI_String", "pass_reward");
                purchaseText.RefreshString();
                purchase = true;
                itemId = dbpass.name;
            }
            else{
                purchaseText.StringReference.SetReference("UI_String", "pass_reward_purchase");
                purchaseText.RefreshString();
                purchase = false;
                itemId = dbpass.name;
            }
            this.passType = dbpass.type;

            passList[itemId].Refresh();

            passExplain.StringReference.Arguments = new[]{new{series=dbpass.series}};
            passExplain.StringReference.SetReference("UI_String", "pass_explain_"+dbpass.type);
            passExplain.RefreshString();
        }
    }


    // Update is called once per frame
    void OnGUI()
    {
        //         //detailText.text += "1";
        //         //Str.LocalizedStr("UI_String", "rifle")+"\n";
        //         //Calc.Log("status active");
                
        //     //Refresh();
        
        if(this.passType!=0){
            int value = Global.data.pass[itemId].prog;      

            passProg.StringReference.Arguments = new[]{new{value=value}};
            passProg.StringReference.SetReference("UI_String", "pass_prog_"+this.passType);
            passProg.RefreshString();
        }
        

        foreach(KeyValuePair<string, PassDC> pass in Global.data.pass){
            if(pass.Value.type!=0){
                int index = (pass.Value.prog-pass.Value.min)/pass.Value.term;
                index -= 1;
                if(index>pass.Value.check.Length) index = pass.Value.check.Length;
                bool bulbOn = false;
                if(index>0){
                    bool buy = false;
                    if(Global.data.wealth[pass.Value.wealth] != 0)
                        buy = true;
                    
                    for(int i=0;i<index;i++){
                        if(pass.Value.check[i]%10 == 0){
                            bulbOn = true;
                            break;
                        }
                        else if(pass.Value.check[i]/10 == 0 && buy){
                            bulbOn = true;
                            break;
                        }
                    }
                }


                this.tapButtonList[pass.Key].SetBulb(bulbOn);
            }
        }
    }

    void OnEnable(){
        this.TapRefresh();
    }

    
}
