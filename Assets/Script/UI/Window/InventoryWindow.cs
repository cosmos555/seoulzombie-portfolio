using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class InventoryWindow : Window
{
    public GameObject scrollView;
    public GameObject itemPrefab;


    private List<int> noList;
    private List<int> indexList; 

    private List<StuffButton> items; //private는 리스트가 좀 다름? 뭐임?
    
    [SerializeField]
    private Dropdown subType;
    private List<string> subTypeList = new List<string>();

    private Locale currentSelectedLocale;

    [SerializeField]
    private FitGauge fitGauge;
    // Start is called before the first frame update
    void Start()
    {
        items = new List<StuffButton>();

        noList = new List<int>();
        indexList = new List<int>();

        foreach(Dropdown.OptionData data in this.subType.options){
            subTypeList.Add(data.text);
            data.text = Str.LocalizedStr("UI_String", data.text);
        }
        this.currentSelectedLocale = LocalizationSettings.SelectedLocale;

        this.subType.value = 1;
        this.subType.value = PlayerPrefs.GetInt("InventorySubType",0);

        this.subType.onValueChanged.AddListener((value)=>{
            PlayerPrefs.SetInt("InventorySubType", value);
            PlayerPrefs.Save();
        });


        DB_Item.ForEachEntity(
            entity => 
            {
                GameObject item = Instantiate(this.itemPrefab);
                item.transform.SetParent(this.scrollView.transform);
                Stuff stuff = new Stuff();
                stuff.type = "item";
                stuff.value = entity.no;
                stuff.count = 0;
                stuff.upgrade = 0;
                StuffButton stuffButton = item.GetComponent<StuffButton>();
                stuffButton.stuff = stuff;
                stuffButton.PopupParent = this.transform;
                //튜토리얼을 위한 코드
                item.transform.localScale = new Vector3(1f,1f,1f);
                items.Add(stuffButton);

                noList.Add(entity.no);
                indexList.Add(99999-(entity.grade*10000+entity.level*1000+entity.no));

            }
        );

        //오더링
        for(int y=0;y<indexList.Count;y++){
            for(int x=0;x<y;x++){
                if(indexList[x]>indexList[y]){
                    int temp = indexList[x];
                    indexList[x] = indexList[y];
                    indexList[y] = temp;
                    temp = noList[x];
                    noList[x] = noList[y];
                    noList[y] = temp;
                }
            }
        }
        foreach(int no in noList){
            items[no].transform.SetAsLastSibling();
        }
    }

    void SetDropDown(){
        int i=0;
        foreach(Dropdown.OptionData data in this.subType.options){
            data.text = Str.LocalizedStr("UI_String", subTypeList[i++]);
        }
    }

    // Update is called once per frame
    void OnGUI()
    {
        this.RefreshInventory();
        
        if(this.currentSelectedLocale != LocalizationSettings.SelectedLocale){
            this.currentSelectedLocale = LocalizationSettings.SelectedLocale;
            this.SetDropDown();
        }
    }

    protected override void TapRefresh(){
            this.fitGauge.gameObject.SetActive(true);
            this.fitGauge.Type = this.tap+"_upgrade";
            this.fitGauge.ForcedReset();
    }


    //     //int i =0;
    //         //i++;


    void RefreshInventory(){
        int i =0;
        foreach(Item item in Global.data.item){
            bool confirm = false;
            if(item.count>0){
                DB_Item dbItem = DB_Item.Entity(i);
                string subType = subTypeList[this.subType.value];
                if(this.tap!="all"){
                    if(dbItem.type == this.tap){
                        if(dbItem.type=="weapon"){
                            if(subType != "all_type_weapon"){
                                if(dbItem.subType == subType) confirm = true;
                            }
                            else confirm = true;
                        }
                        else confirm = true;
                    }
                }
                else 
                {
                    if(dbItem.type=="weapon"){
                        if(subType != "all_type_weapon"){
                            if(dbItem.subType == subType) confirm = true;
                        }
                        else confirm = true;
                    }
                    else confirm = true;
                }

            }


            if(confirm){
                if(!items[i].gameObject.activeSelf) items[i].gameObject.SetActive(true);
            }
            else{
                if(items[i].gameObject.activeSelf) items[i].gameObject.SetActive(false);
            }


            i++;
        }
    }
}
