using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummonWindow : Window
{
    public string summonType = "weapon";

    
    [SerializeField]
    private GameObject _machine,itemSummonButtons,skillSummonButtons,ratetableButton,pickupSummonButton,pickupRewardButton;
    public SummonMachine machine;

    public FitGauge fitGauge;

    [SerializeField]
    private Gauge pickupGauge;

    [SerializeField]
    private Dropdown dropdown;

    [SerializeField]
    private PickupDC pickupDC;
    public PickupDC PickupDC{
        get{return this.pickupDC;}
    }

    [SerializeField]
    private PickupList pickupList;


    private List<string> weaponTypeList = new List<string>();

    public bool summoning = false;
    // Start is called before the first frame update
    void Start()
    {
        this.machine = _machine.GetComponent<SummonMachine>();


        foreach(Dropdown.OptionData data in this.dropdown.options){
            weaponTypeList.Add(data.text);
            data.text = Str.LocalizedStr("UI_String", data.text);
        }

        this.dropdown.value = 1;
        this.dropdown.value = 0;


        this.dropdown.onValueChanged.AddListener((value)=>{
            this.summonType = this.weaponTypeList[value];
            this.fitGauge.Type = this.summonType+"_summon_exp";
            this.fitGauge.ForcedReset();
        });
    }

    // Update is called once per frame
    void Update()
    {
        if(this.pickupGauge.gameObject.activeSelf){
            if(this.pickupDC != null){
                int cnt = this.pickupDC.list.Count;
                int maxCnt = Global.data.active.Count;
                int max = 20;
                this.pickupGauge.SetValue(Global.data.wealth.pickup,max,0);
                if(Global.data.wealth.pickup>=max){
                    this.pickupSummonButton.SetActive(false);
                    this.pickupRewardButton.SetActive(true);
                }
                else{
                    this.pickupSummonButton.SetActive(true);
                    this.pickupRewardButton.SetActive(false);
                }
            }
            
        }
    }
    public bool PickupCall(){
        if(Global.data.wealth.pickup>=20){
            return true;
        }
        return false;
    }

    public void SetPickup(PickupDC pickup){
        pickupDC = pickup;
        pickupList.List = pickup.list;
    }

    protected override void TapRefresh(){


        if(this.tap=="skill"){
            this.summonType = "skill";
            this.dropdown.gameObject.SetActive(false);
            this.itemSummonButtons.SetActive(false);
            this.skillSummonButtons.SetActive(true);
            this.ratetableButton.SetActive(false);
            this.pickupList.gameObject.SetActive(false);
        }
        else if(this.tap=="pickup"){
            this.summonType = "skill";
            this.dropdown.gameObject.SetActive(false);
            this.itemSummonButtons.SetActive(false);
            this.skillSummonButtons.SetActive(false);
            this.ratetableButton.SetActive(false);
            this.pickupList.gameObject.SetActive(true);
        }
        else{
            this.dropdown.gameObject.SetActive(true);
            this.summonType = this.weaponTypeList[this.dropdown.value];
            this.itemSummonButtons.SetActive(true);
            this.skillSummonButtons.SetActive(false);
            this.ratetableButton.SetActive(true);
            this.pickupList.gameObject.SetActive(false);
        }

        this.fitGauge.Type = this.summonType+"_summon_exp";
        this.fitGauge.ForcedReset();
        
    }

}
