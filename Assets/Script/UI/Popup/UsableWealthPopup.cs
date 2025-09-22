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

public class UsableWealthPopup : Popup
{


    [SerializeField]
    private LocalizeStringEvent name;

    [SerializeField]
    private Transform content;

    [SerializeField]
    private SimpleEventButton purchaseButton;

    [SerializeField]
    private QuitPopupButton quitButton;


    [SerializeField]
    private SimpleEventButton plusButton,minusButton,maxButton,minButton;

    [SerializeField]
    private TextMeshProUGUI countText;

    private int count = 1,min=1,max=1;
    private string type;


    private int wealthNo;
    public int WealthNo{
        get{return wealthNo;}
        set{wealthNo = value;}
    }
    private int wealth;

   
    // Start is called before the first frame update
    void Start()
    {
        base.Start();

        switch(this.wealthNo){
            case 15://드랍박스1
                this.max = Global.data.wealth.dropBox1;
            break;
            case 16://드랍박스2
                this.max = Global.data.wealth.dropBox2;
            break;
            case 17://드랍박스3
                this.max = Global.data.wealth.dropBox3;
            break;
            case 18://드랍박스4
                this.max = Global.data.wealth.dropBox4;
            break;
        }

        if(this.max==0) this.quitButton.Execute();    //0이면 뭔가 잘못된거임

        count = 1;
        countText.text = count.ToString();

        
        plusButton.callback = () => {
            if(count < max)
                count++;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
        };
        minusButton.callback = () => {
            if(count > min)
                count--;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
        };
        maxButton.callback = () => {
            count = max;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
        };
        minButton.callback = () => {
            count = min;
            countText.text = count.ToString();
            countText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f).OnComplete(()=>{
                countText.transform.localScale = new Vector3(1f,1f,1f);
            });
        };

        purchaseButton.callback = () => {

            if(this.max>=this.count){
                List<Stuff> list = null;
                switch(this.wealthNo){
                    case 15://드랍박스1
                        Global.data.PlayerGetWealth(15,-this.count);
                        list = Calc.DropItems(this.count,1);
                    break;
                    case 16://드랍박스2
                        Global.data.PlayerGetWealth(16,-this.count);
                        list = Calc.DropItems(this.count,2);
                    break;
                    case 17://드랍박스3
                        Global.data.PlayerGetWealth(17,-this.count);
                        list = Calc.DropItems(this.count,3);
                    break;
                    case 18://드랍박스4
                        Global.data.PlayerGetWealth(18,-this.count);
                        list = Calc.DropItems(this.count,4);

                        
                    break;
                }

                if(list!=null){
                    Global.data.PlayerGetStuffs(list);

                    GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
                    popup.GetComponent<LightRewardPopup>().Rewards = list;
                }
                
                Global.data.SaveDicAdd("wealth",true);
                this.quitButton.Execute();
            }
            
            
        };

        this.Refresh();
    }


    public void Refresh(){
        
        StuffButton stuff = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, this.content).GetComponent<StuffButton>();

        stuff.stuff.type = "wealth";
        stuff.stuff.value = wealthNo;
        stuff.stuff.count = 1;
        stuff.JustView = true;
    }

    // Update is called once per frame
    void OnGUI()
    {
        
    }

    
}
