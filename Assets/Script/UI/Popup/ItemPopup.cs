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

public class ItemPopup : Popup
{
    
    [SerializeField]
    private GameObject quitButton,equipButton,unequipButton,image,upgradeButton,promotionButton,ammoIcon,star;
    [SerializeField]
    private LocalizeStringEvent name,type,subType;


    [SerializeField]
    private Text upgrade,promotionText,ammo;
    [SerializeField]
    private TMPro.TextMeshProUGUI upgradePrice;
    public GameObject explain;
    public int itemNo=0;

    public int gold,parts;

    
    [SerializeField]
    private Image borderImage;

    private List<GameObject> stars = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        
        this.Refresh();
        
    }
    public void Upgrade(){
        this.Refresh();
    }
    private void SetGrade(int grade){
        for(int x=0;x<stars.Count;x++){
            Destroy(stars[x]);
        }
       
        Color gradeColor = Calc.GradeColor(grade);

        for(int x=0;x<grade;x++){
            GameObject g = Instantiate(star, this.borderImage.transform.position, Quaternion.identity);
            float posx = ((float)x*28)-(Mathf.Floor((float)grade/2f))*28 + (14*((grade+1)%2));

            g.transform.parent = this.borderImage.transform;
            g.transform.localScale = new Vector3(1f,1f,1f);
            g.GetComponent<RectTransform>().anchoredPosition  = new Vector3(posx,0f,0f);
            g.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,1f);
            g.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,1f);

            g.GetComponent<Image>().color = gradeColor;

            stars.Add(g);
        }
        this.borderImage.color = gradeColor;
    }

    public void Refresh(){
        var item = DB_Item.Entity(this.itemNo);
        if(item != null){
            if(Global.data.item[this.itemNo].count<1){
                equipButton.SetActive(false);
                unequipButton.SetActive(false);
                upgradeButton.SetActive(false);
                promotionButton.SetActive(false);
            }
            
            var upgrade = Global.data.item[this.itemNo].upgrade;
            this.upgrade.text = "+"+upgrade;

            
            var img = this.image.GetComponent<Image>();
            img.sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
            
            SetGrade(item.grade);

            name.StringReference.SetReference("ItemName", item.name);
            name.RefreshString();

            type.StringReference.SetReference("UI_String", item.type);
            type.RefreshString();


            if(item.subType!=null){
                subType.StringReference.SetReference("UI_String", item.subType);
                subType.RefreshString();
            }

            if(item.weapon!=null){  //무기일경우
                if(item.weapon.ammo==0){
                    ammoIcon.SetActive(false);
                    ammo.text = "";
                }
                else{
                    ammoIcon.SetActive(true);
                    ammo.text = item.weapon.ammo.ToString();
                }
            }
            else ammoIcon.SetActive(false);
            
            
            this.equipButton.GetComponent<ItemEquipButton>().itemNo = this.itemNo;
            this.unequipButton.GetComponent<ItemEquipButton>().itemNo = this.itemNo;
            this.upgradeButton.GetComponent<ItemUpgradeButton>().itemNo = this.itemNo;
            this.promotionButton.GetComponent<PromotionButton>().itemNo = this.itemNo;

            if(item.promotion==-1) this.promotionButton.SetActive(false);


            var player = Global.player;
            var e = player.equip.GetType().GetField(item.type);
            if(this.itemNo == (int)e.GetValue(player.equip)) {
                this.equipButton.SetActive(false);
                this.unequipButton.SetActive(true);
            }
            
            string priceText = "";
            if(upgrade%10==0 && upgrade > 0)
                parts = (item.grade*10*(upgrade));
            else
                parts = 0;
            gold = ((1000*item.grade)*(upgrade+1));
            if(parts>0) {
                if(item.type=="weapon") priceText = "<sprite=7> ";
                else priceText = "<sprite=6> ";
                priceText += parts.ToString("#,#0")+"\n";
            }
            priceText += "<sprite=3> "+gold.ToString("#,#0");
            upgradePrice.text = priceText;

            string countText = "";
            if(Global.data.item[this.itemNo].count>4)
                countText += "<color=#00ff00>"+(Global.data.item[this.itemNo].count-1)+"/4</color>\n";
            else
                countText += (Global.data.item[this.itemNo].count-1)+"/4\n";
            promotionText.text = countText;


            string explain = "";
            var list = typeof(Stat).GetFields();
            foreach(var prop in list){
                string name = Str.LocalizedStr("UI_String", prop.Name);
        
                
                var val = item.stat.GetType().GetField(prop.Name).GetValue(item.stat);
                float isFloat = (float)System.Convert.ToDouble(val);
                int outI;
                string v;

                float lVal = (float)System.Convert.ToDouble(item.lStat.GetType().GetField(prop.Name).GetValue(item.lStat));

                isFloat += (lVal * upgrade);

                if(int.TryParse(val.ToString(),out outI))
                    v = ""+Calc.NumberStr((long)isFloat);
                else
                    v = (isFloat * 100f) + "%";

                if(isFloat != 0f){
                    if(isFloat > 0f) explain += name + " : <color=green>" + v + "</color>\n";
                    else explain += name + " : <color=red>" + v + "</color>\n";
                }
            }
            this.explain.GetComponent<TMPro.TextMeshProUGUI>().text = explain;
        }
    }
    void OnStringChanged(string s)
    {
    }
    // Update is called once per frame
    void OnGUI()
    {
       
        
    }

    
}
