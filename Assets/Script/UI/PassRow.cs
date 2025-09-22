using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassRow : MonoBehaviour
{
    [SerializeField]
    private RectTransform barBackground,bar;

    private int value=0;
    public int Value{
        get{
            return value;
        }
        set{
            this.value = value;
            SetText();
        }
    }

    private int prog=0;

    private int no =0;
    public int No{
        get{
            return no;
        }
        set{
            this.no = value;
        }
    }

    private string passName;
    public string PassName{
        get{
            return passName;
        }
        set{
            this.passName = value;
        }
    }
    
    private float min=0f,max=0f;
    public float Min{
        get{
            return min;
        }
        set{
            this.min = value;
        }
    }

    public float Max{
        get{
            return max;
        }
        set{
            this.max = value;
        }
    }

    private bool last = false;
    public bool Last{
        get{
            return last;
        }
        set{
            this.last = value;
        }
    }

    private int wealth = 0;
    public int Wealth{
        get{
            return wealth;
        }
        set{
            this.wealth = value;
        }
    }

    private bool on = false;

    [SerializeField]
    private bool first = false;

    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private StuffButton freeStuff,paidStuff;
    public StuffButton FreeStuff{
        get{
            return freeStuff;
        }
        set{
            freeStuff = value;
        }
    }
    public StuffButton PaidStuff{
        get{
            return paidStuff;
        }
        set{
            paidStuff = value;
        }
    }

    [SerializeField]
    private PassRewardButton freeRewardButton,paidRewardButton;
  
    // Start is called before the first frame update
    void Start()
    {
        if(last||first)
            barBackground.sizeDelta = new Vector2(20f,100f);

        if(freeRewardButton!=null){
            freeRewardButton.callback = ()=>{
                Receive(freeStuff.stuff);
            };
        }
        
        if(paidRewardButton!=null)
        {
            paidRewardButton.callback = ()=>{
                Receive(paidStuff.stuff,false);
            };
        }
    }

    public void ReceiveAll(){
        if(freeRewardButton!=null) Receive(freeStuff.stuff);
        if(paidRewardButton!=null) Receive(paidStuff.stuff,false);
    }

    public void Receive(Stuff stuff,bool free = true){
        if(free){
            if(freeRewardButton.locked) return;
            if(Global.data.pass[passName].check[this.no]%10>=1) return;
        }
        else {
            if(paidRewardButton.locked) return;
            if(Global.data.pass[passName].check[this.no]/10>=1) return;
        }
        if(this.on){
            
            List<Stuff> rewardList = new List<Stuff>();
            
            rewardList.Add(stuff);

            Global.data.PlayerGetStuffs(rewardList);

            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
            popup.GetComponent<LightRewardPopup>().Rewards = rewardList;

            if(free) Global.data.pass[passName].check[this.no] += 1;
            else Global.data.pass[passName].check[this.no] += 10;

            Global.data.SaveDicAdd("pass",true);
            this.Refresh();
        }
    }

    void SetText(){
        this.text.text = value.ToString();
    }

    public void Refresh(){
        float rate = (float)(Global.data.pass[passName].prog-min)/(float)(max-min);
        if(rate < 0) rate = 0f;
        else if(rate > 1) rate = 1f;
        if(last||first)
            bar.sizeDelta = new Vector2(20f,100f*rate);
        else
            bar.sizeDelta = new Vector2(20f,200f*rate);
        prog = Global.data.pass[passName].prog;
        if(!first){
            if(prog>=this.value){//획득 가능할 떄

                int free = 0;
                free = Global.data.pass[passName].check[this.no]%10;
                this.on = true;
                if(free>=1){
                    if(freeRewardButton!=null)
                        freeRewardButton.SetCheck(true);
                }
                else{
                    if(freeRewardButton!=null)
                        freeRewardButton.SetCheck(false);
                }

                if(Global.data.wealth[this.wealth]>=1){//패스 구매한 경우}
                    int paid = 0;
                    paid = Global.data.pass[passName].check[this.no]/10;
                    if(paid>=1){
                        if(paidRewardButton!=null)
                            paidRewardButton.SetCheck(true);
                    }
                    else{
                        if(paidRewardButton!=null)
                            paidRewardButton.SetCheck(false);
                    }
                }
                else{
                    if(paidRewardButton!=null)
                        paidRewardButton.SetLock(true);
                }
            }
            else{
                if(freeRewardButton!=null)
                    freeRewardButton.SetLock(true);
            }
        }
    }

    // Update is called once per frame
    void OnGUI()
    {   
        if(passName == null) return;
        if(Global.data.pass.ContainsKey(passName) == false) return;
        if(prog != Global.data.pass[passName].prog){
            this.Refresh();
        }
    }

}
