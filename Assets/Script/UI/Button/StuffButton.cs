using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using DG.Tweening;
using TMPro;

public class StuffButton : ButtonAnimation
{
    public Stuff stuff;
    
    private ButtonAnimation buttonAnimation; 

    [SerializeField]
    protected GameObject star,equip,nothave;

    [SerializeField]
    private bool usableWealth = false;

    [SerializeField]
    private Image background,icon,icon2,cover,borderImage;

    [SerializeField]
    private Transform popupParent;
    public Transform PopupParent{
        get{return popupParent;}
        set{popupParent = value;}
    }

    [SerializeField]
    private LocalizeStringEvent type,level;

    [SerializeField]
    protected Text counter,upgradeText;

    [SerializeField]
    protected TextMeshProUGUI weaponType;

    [SerializeField]
    private StuffEffect effect;

    private int maxCount = 4;
    public int MaxCount{
        get{return maxCount;}
        set{maxCount = value;}
    }

    [SerializeField]
    private bool justView = false;
    public bool JustView{
        get{return justView;}
        set{justView = value;}
    }

    [SerializeField]
    private GameObject newObject;

    [SerializeField]
    private bool collection = false;
    public bool Collection{
        get{return collection;}
        set{collection = value;}
    }

    [SerializeField]
    private MiniFitGauge gauge;


    private bool open = true;
    private float openStart = 0f;

    private long count = -1;
    protected int upgrade = 0;

    private int gender = 0;


    private Color gradeColor;

    private List<GameObject> stars = new List<GameObject>();

    [SerializeField]
    private float boxSize = 200;
    public float BoxSize{
        get{return boxSize;}
        set{boxSize = value;}
    }

    private float _boxSize = 200;
    private float scaleRate = 1f;

    //

    protected void Start()
    {
        base.Start();
        this.scaleRate = this.boxSize/this._boxSize;
        if(Global.info != null)
        {
            if(this.stuff.type=="item"){
                var item = DB_Item.Entity(this.stuff.value);
                if(item != null){
                    icon.gameObject.SetActive(false);
                    icon2.gameObject.SetActive(true);
                    var image = this.icon2;
                    image.sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
                    this.gender = Global.data.Gender();
                    
                    image.SetNativeSize();

                    //스케일 조정
                    
                    
                    string sType = Str.ItemTypeString(item.type);
                    this.type.StringReference.SetReference("UI_String", sType);
                    this.type.RefreshString();


                    this.level.StringReference.Arguments = new[]{item};
                    this.level.StringReference.SetReference("UI_String", "nstep");
                    this.level.RefreshString();

                    gradeColor = Calc.GradeColor(item.grade);
                    

                    for(int x=0;x<item.grade;x++){
                        GameObject g = Instantiate(star, this.transform.position, Quaternion.identity);
                        float posx = ((float)x*(28*this.scaleRate))-(Mathf.Floor((float)item.grade/2f))*(28*this.scaleRate) + (14*((item.grade+1)%2));


                        g.transform.parent = this.transform;
                        g.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);
                        g.GetComponent<RectTransform>().anchoredPosition  = new Vector3(posx,0f,0f);
                        g.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,1f);
                        g.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,1f);

                        g.GetComponent<Image>().color = gradeColor;

                        stars.Add(g);
                    }
                    this.borderImage.color = gradeColor;
                    this.effect.SetColor(gradeColor);

                    this.upgradeText.text = "+"+this.upgrade;

                    this.upgradeText.gameObject.SetActive(true);

                    this.icon2.transform.localScale = new Vector3(this.scaleRate*4f,this.scaleRate*4f,this.scaleRate*4f);


                }
            }
            else if(this.stuff.type=="skin"){
                var item = DB_Skin.Entity(this.stuff.value);
                if(item != null){
                    icon.gameObject.SetActive(false);
                    icon2.gameObject.SetActive(true);

                    var image = this.icon2;
                    image.sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
                    
                    this.gender = Global.data.Gender();
                    image.SetNativeSize();
                    

                    string sType = Str.ItemTypeString(item.type);
                    this.type.StringReference.SetReference("UI_String", sType);
                    this.type.RefreshString();

                    this.level.StringReference.SetReference("UI_String", "skin_type");
                    this.level.RefreshString();

                    this.gauge.gameObject.SetActive(false);
                    this.counter.gameObject.SetActive(false);


                }
            }
            else if(this.stuff.type == "active"){
                var active = DB_Active.Entity(this.stuff.value);
                if(active != null){
                    
                    icon.gameObject.SetActive(true);
                    icon2.gameObject.SetActive(false);

                    var image = this.icon;
                    image.sprite = active.icon;
                    this.icon.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);

                    this.level.gameObject.SetActive(false);


                    if(this.upgrade>=120)
                        this.upgradeText.text = "MAX LV";
                    else
                        this.upgradeText.text = this.upgrade+" LV";

                    this.type.gameObject.SetActive(false);
                    this.upgradeText.gameObject.SetActive(true);

                    int grade = this.upgrade/10;
                    if(grade>7) grade = 7;

                    
                    SetGrade(grade);


                    string wType = "";
                    if(active.weapon.Contains("melee")) wType += "<sprite=17>";
                    if(active.weapon.Contains("staff")) wType += "<sprite=15>";
                    if(active.weapon.Contains("rifle")) wType += "<sprite=13>";
                    weaponType.text = wType;
                }
            }
            else if(this.stuff.type == "passive"){
                var passive = DB_Passive.Entity(this.stuff.value);
                if(passive != null){
                    icon.gameObject.SetActive(true);
                    icon2.gameObject.SetActive(false);

                    var image = this.icon;
                    image.sprite = passive.icon;
                    this.icon.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);

                    this.level.gameObject.SetActive(false);


                    this.upgradeText.text = this.upgrade+" LV";

                    this.type.gameObject.SetActive(false);
                    this.upgradeText.gameObject.SetActive(true);

                }
            }
            else if(this.stuff.type=="wealth"){

                
                icon.gameObject.SetActive(false);
                icon2.gameObject.SetActive(true);

                this.type.gameObject.SetActive(false);
                this.counter.text = Calc.NumberStr(stuff.count);

                this.level.StringReference.SetReference("WealthName",""+stuff.value);
                this.level.RefreshString();

                this.icon2.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);
                var image = this.icon2;

                int wealthNo = stuff.value-1;
                if(44 <= wealthNo && wealthNo <= 58) //패스인 경우
                {
                    image.sprite = Global.controller.wealthIconList[44];
                    image.SetNativeSize();
                }
                else if(59 <= wealthNo && wealthNo <= 61) //이벤트 티켓 경우
                {
                    image.sprite = Global.controller.wealthIconList[59];
                    image.SetNativeSize();
                }
                else{
                    image.sprite = Global.controller.wealthIconList[wealthNo];
                    image.SetNativeSize();
                }

                
            }

            //장비알림 스케일 조절
            this.equip.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);

            //justView의 경우
            if(this.justView || this.collection)
            {
                this.upgradeText.gameObject.SetActive(false);

                this.type.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);
                this.level.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);
                this.counter.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);

                
            }

            if(this.justView){
                if(this.stuff.count<=1){
                    this.counter.gameObject.SetActive(false);
                }
            }

            //최초refresh
            if(this.stuff.type!="wealth"){
                this.count = this.stuff.count;
                this.refresh();
            }
            
        }

        
    }

    private void SetGrade(int grade){
        for(int x=0;x<stars.Count;x++){
            Destroy(stars[x]);
        }
        
        gradeColor = Calc.GradeColor(grade);

        for(int x=0;x<grade;x++){
            GameObject g = Instantiate(star, this.transform.position, Quaternion.identity);
            float posx = ((float)x*(28*this.scaleRate))-(Mathf.Floor((float)grade/2f))*(28*this.scaleRate) + (14*((grade+1)%2));

            g.transform.SetParent(this.transform);
            g.transform.localScale = new Vector3(this.scaleRate,this.scaleRate,this.scaleRate);
            g.GetComponent<RectTransform>().anchoredPosition  = new Vector3(posx,0f,0f);
            g.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,1f);
            g.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,1f);

            g.GetComponent<Image>().color = gradeColor;

            stars.Add(g);
        }
        this.borderImage.color = gradeColor;
        this.effect.SetColor(gradeColor);
       
    }

    public void SetNew(bool on){
        if(this.newObject!=null)
        {
            if(on && !this.justView){
                if(!this.newObject.activeSelf)
                    newObject.SetActive(true);
            }
            else{
                if(this.newObject.activeSelf)
                    newObject.SetActive(false);
            }
        }
    }
    
    protected virtual void refresh(){
        Color color = new Color();
        color.r=1;
        color.g=1;
        color.b=1;
        color.a=1;

        if(this.stuff.type == "active"){
            maxCount = 0;
            if((this.stuff.upgrade+1)%10==0)
                maxCount = 0+(this.stuff.upgrade+1)/10;
        }
        
        if(maxCount>0 && !this.justView){
            if(this.count>maxCount){
                color.r=0;
                color.g=1;
                color.b=0;
                color.a=1;
            }
        }

        this.counter.color = color;
        
        if(this.stuff.type!="passive"){
            if(this.count>0) {
                if(this.justView)
                    this.counter.text = (this.count).ToString();
                else if(maxCount==0)
                    this.counter.text = (this.count-1).ToString();
                else
                    this.counter.text = (this.count-1)+"/"+maxCount;
                this.nothave.SetActive(false);

                float rate = 0f;
                if(maxCount!=0) {
                    if(!this.justView){
                        if(this.count>maxCount) rate = 1f;
                        else rate = (float)(this.count-1)/(float)maxCount;
                    }
                    
                }
                this.gauge.Value = rate;
            } 
            else{
                if(this.collection)
                    this.counter.text = "0/"+maxCount;
                else
                    this.counter.text = "";
                if(this.justView || this.collection)
                    this.nothave.SetActive(false);
                else
                    this.nothave.SetActive(true);
            }
        }
        else{
            this.counter.text = "";
            this.upgradeText.text = this.stuff.upgrade+" LV";
            if(this.stuff.upgrade>0){
                this.nothave.SetActive(false);
            }
            else{
                if(this.justView || this.collection)
                    this.nothave.SetActive(false);
                else
                    this.nothave.SetActive(true);
            }
        }
        

        if(this.stuff.type=="active"){
            
            if(this.stuff.upgrade>=120)
                this.upgradeText.text = "MAX LV";
            else
                this.upgradeText.text = this.stuff.upgrade+" LV";

            if(this.upgrade/10 != this.stuff.upgrade/10){
                int grade = this.stuff.upgrade/10;
                if(grade>7) grade = 7;
                SetGrade(grade);
            }
        }
        else if(this.stuff.type=="item"){
            this.upgradeText.text = "+"+this.stuff.upgrade;
        }
        else if(this.stuff.type=="skin"){
            SetGrade(Global.data.skin[this.stuff.value].stat.Count);
        }
        this.upgrade = this.stuff.upgrade;
    }
    protected void OnGUI()
    {
        if(this.open) {
            base.OnGUI();
        }
        else{   //애니메이션관련
            var now = Time.time * 1000;
            var prog = (now - this.openStart) / 1000;

            prog = EasingFunctions.callName(easingFunction,1.5f,1f,prog);

            transform.localScale = new Vector3(prog,prog,prog);
            Color c = this.cover.color;
            c.a = (prog-1f)*2;
            this.cover.color = c;


            if(this.openStart + 1000 < now)
            {
                this.cover.gameObject.SetActive(false);
                this.openStart=0f;
                this.open=true;
            }

            
        }
        if(this.stuff.type!="wealth"){

            if(this.justView){

            }
            else
            {       
                switch(this.stuff.type){//동기화
                    case "item":
                        this.stuff.count = Global.data.item[this.stuff.value].count;
                        this.stuff.upgrade = Global.data.item[this.stuff.value].upgrade;
                    break;
                    case "active":
                        this.stuff.count = Global.data.active[this.stuff.value].count;
                        this.stuff.upgrade = Global.data.active[this.stuff.value].upgrade;
                    break;
                    case "passive":
                        this.stuff.upgrade = Global.data.passive[this.stuff.value].level;
                    break;
                    case "skin":
                        this.stuff.count = Global.data.skin[this.stuff.value].count;
                        this.stuff.upgrade = Global.data.skin[this.stuff.value].stat.Count;
                    break;
                }
                if(this.stuff.count != this.count){//개수가 변경된 경우
                    this.count = this.stuff.count;
                    
                    refresh();

                }
            }
                
            if(this.stuff.upgrade != this.upgrade){

                refresh();
                
            }
            
            
        }
        

        if(this.stuff.type=="item"){
            var item = DB_Item.Entity(this.stuff.value);
            var player = Global.player;
            var e = player.equip.GetType().GetField(item.type);
            if(this.stuff.value == (int)e.GetValue(player.equip)) {
                if(!this.equip.activeSelf) this.equip.SetActive(true);
            }else{
                if(this.equip.activeSelf) this.equip.SetActive(false);
            }
            if(Global.data.item[this.stuff.value].s == 1)
                this.SetNew(true);
            else
                this.SetNew(false);

            if(this.gender != Global.data.Gender()){
                var image = this.icon2;
                image.sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
                this.gender = Global.data.Gender();
                image.SetNativeSize();
            }
        }
        else if(this.stuff.type=="active"){
            bool equip = false;
            foreach(var quickslot in Global.data.quickslot){
                if(quickslot.value == this.stuff.value){
                    equip = true;
                    break;
                }
            }

            if(equip){
                if(!this.equip.activeSelf) this.equip.SetActive(true);
            }
            else{
                if(this.equip.activeSelf) this.equip.SetActive(false);
            }

            if(Global.data.active[this.stuff.value].s == 1)
                this.SetNew(true);
            else
                this.SetNew(false);
        }
        else if(this.stuff.type=="skin"){
            var skin = DB_Skin.Entity(this.stuff.value);
            var player = Global.player;
            var e = player.equipSkin.GetType().GetField(skin.type);
            if(this.stuff.value == (int)e.GetValue(player.equipSkin)) {
                if(!this.equip.activeSelf) this.equip.SetActive(true);
            }else{
                if(this.equip.activeSelf) this.equip.SetActive(false);
            }

            if(Global.data.skin[this.stuff.value].s == 1)
                this.SetNew(true);
            else
                this.SetNew(false);

            if(this.gender != Global.data.Gender()){
                var image = this.icon2;
                image.sprite = Global.data.itemIcon.row[skin.icon].img[Global.data.Gender()];
                this.gender = Global.data.Gender();
                image.SetNativeSize();
            }
                  
        }
        

    }

    public void SetCount(int cnt){  //wealth용 개수 설정
        this.stuff.count = cnt;
        this.counter.text = Calc.NumberStr(cnt);
    }


    public void OpenEffect(){
        this.open = false;
        this.openStart = Time.time * 1000;
        this.cover.gameObject.SetActive(true);

        if(this.stuff.type=="item"){
            var item = DB_Item.Entity(this.stuff.value);
            if(item.grade>=4) this.effect.gameObject.SetActive(true);

            if(item.grade<=4){
                Global.soundManager.Play("GetItemUnder4");
            }
            else{
                Global.soundManager.Play("GetItem"+item.grade);
            }
        }
        else if(this.stuff.type=="active"){
            var active = DB_Active.Entity(this.stuff.value);
            if(active.grade>=4) this.effect.gameObject.SetActive(true);
            Global.soundManager.Play("GetItemUnder4");
        }
        else{
            Global.soundManager.Play("GetItemUnder4");
        }
    }

    
    public override void Execute()
    {
        Transform t = this.popupParent;
        if(t==null) t = Global.controller.transform;
        if(this.stuff.type=="item"){
            if(Global.data.item[this.stuff.value].s == 1){
                Global.data.item[this.stuff.value].s = 0;
                this.SetNew(false);
            }
            GameObject p = Instantiate(Global.controller.prefabList["ItemPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
            p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
            p.GetComponent<ItemPopup>().itemNo = this.stuff.value;
        }
        else if(this.stuff.type=="active"){
            GameObject p = Instantiate(Global.controller.prefabList["ActivePopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
            p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
            p.GetComponent<ActivePopup>().activeNo = this.stuff.value;
            if(Global.data.active[this.stuff.value].s == 1){
                Global.data.active[this.stuff.value].s = 0;
                this.SetNew(false);
            }
        }
        else if(this.stuff.type=="skin"){
            GameObject p = Instantiate(Global.controller.prefabList["SkinPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
            p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
            p.GetComponent<SkinPopup>().skinNo = this.stuff.value;
            if(Global.data.skin[this.stuff.value].s == 1){
                Global.data.skin[this.stuff.value].s = 0;
                this.SetNew(false);
            }
        }
        else if(this.stuff.type=="passive"){
            GameObject p = Instantiate(Global.controller.prefabList["PassivePopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
            p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
            p.GetComponent<PassivePopup>().passiveNo = this.stuff.value;
        }
        else if(this.stuff.type=="wealth"){

            if(usableWealth){
                GameObject p = Instantiate(Global.controller.prefabList["UsableWealthPopup"], new Vector3(0f,0f,0f), Quaternion.identity, t);
                p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                p.GetComponent<UsableWealthPopup>().WealthNo = this.stuff.value;
            }
            else{
                string name = "";
                switch(this.stuff.value){
                    case 1:
                        name = "gold";
                    break;
                    case 2:
                        name = "dia";
                    break;
                    case 3:
                        name = "exp";
                    break;
                    case 4:
                        name = "part_weapon";
                    break;
                    case 5:
                        name = "part_cloth";
                    break;
                    case 6:
                        name = "mileage";
                    break;
                    case 7:
                        name = "ticket_search";
                    break;
                    case 8:
                        name = "ticket_defence";
                    break;
                    case 9:
                        name = "ticket_mine";
                    break;
                    case 10:
                        name = "ticket_raid";
                    break;
                    case 11:
                        name = "dice";
                    break;
                    case 12:
                        name = "item_summon_token";
                    break;
                    case 13:
                        name = "skill_summon_token";
                    break;
                    case 14:
                        name = "adoff";
                    break;
                    case 15:
                        name = "dropBox1";
                    break;
                    case 16:
                        name = "dropBox2";
                    break;
                    case 17:
                        name = "dropBox3";
                    break;
                    case 18:
                        name = "dropBox4";
                    break;
                    case 60: case 61: case 62:
                        name = "event_ticket";
                    break;
                    case 81:
                        name = "relic";
                    break;
                    case 83:
                        name = "ticket_pvp";
                    break;
                }

                if(name!=""){
                    Global.controller.SmallExplainPopup(this.transform.position,name);
                    this.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
                        this.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                            
                        });
                    });
                }
            }
            
            
        }
        
    }
}
