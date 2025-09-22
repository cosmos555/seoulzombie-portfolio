using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class QuickSlotButton : ButtonAnimation
{
    [SerializeField]
    private int no;

    private int preset = 0;
    public int Preset {
        get{
            return preset;
        }
        set{
            preset = value;
        }
    }
    
    private QuickSlotDC data;
    public QuickSlotDC Data{
        get{
            return data;
        }
        set{
            data = value;
        }
    }

    [SerializeField]
    private string type;

    [SerializeField]
    private RectTransform cover;
    [SerializeField]
    private Image outline,icon;
    [SerializeField]
    private Controller controller;

    [SerializeField]
    private GameObject levelCover,weaponCover,spCover;
    [SerializeField]
    private Text level,textTime;

    [SerializeField]
    private int unlockLevel = 0;

    private bool weaponLock = false;
    public bool WeaponLock {
        get{
            return weaponLock;
        }
        set{
            weaponLock = value;
            if(weaponLock){
                if(!weaponCover.activeSelf) weaponCover.SetActive(true);
                this.auto = false;
            }
            else{
                if(weaponCover.activeSelf) weaponCover.SetActive(false);
            }
        }
    }
    [SerializeField]
    private int needSp = 0;
    public int NeedSp {
        get{
            return needSp;
        }
        set{
            needSp = value;
        }
    }

    private float rate = 0f;
    public float Rate {
        get{
            return rate;
        }
        set{
            rate = value;
        }
    }
    private float shineTime = 0f;
    private float shineTerm = 1000f;


    private bool refresh = true;
    public bool Refresh {
        get{
            return refresh;
        }
        set{
            refresh = value;
        }
    }


    [SerializeField]
    private bool auto = false;
    public bool Auto {
        get{
            return auto;
        }
        set{
            if(data.value != -1){
                auto = value;
                this.SetOutlineAlpha(0f);
                shineTime = Time.time * 1000;

                
                if(auto) PlayerPrefs.SetInt("QuickSlot"+no, 1);
                else PlayerPrefs.SetInt("QuickSlot"+no, 0);
            
            }
        }
    }

    private float bounceTime = 0f;
    private void Start()
    {
        base.Start();
        this.SetOutlineAlpha(0f);

        this.unlockLevel = Mathf.FloorToInt(Mathf.Pow(no+1,2f))+10*(no+1)-11;
        level.text = "Lv "+unlockLevel.ToString();
        
    }
 
    void OnGUI(){
        base.OnGUI();
        var now = Time.time * 1000;
        
        if(Global.data != null) data = Global.data.quickslot[this.DataNo()];

        if(refresh){
            if(Global.data.dataLoaded){//레벨 체크
                if(Global.data.level < unlockLevel){
                    if(!levelCover.activeSelf) levelCover.SetActive(true);
                }
                else{
                    if(levelCover.activeSelf) levelCover.SetActive(false);
                }
            }

            if(this.data.value != -1){
                if(Global.player.equip.weapon != -1)
                {
                    var wInfo = DB_Item.Entity(Global.player.equip.weapon);
                    var aInfo = DB_Active.Entity(this.data.value);
                    if(aInfo.weapon == "none")
                        this.WeaponLock = false;
                    else{
                        if(aInfo.weapon.Contains(wInfo.subType))
                            this.WeaponLock = false;
                        else
                            this.WeaponLock = true;
                    }
                }
            }
            else{
                this.WeaponLock = false;
            }
            
            if(type != "activequickselect"){
                if(PlayerPrefs.GetInt("QuickSlot"+no,0)==1){
                    this.Auto = true;
                }
            }

            this.needSp = 0;

            refresh = false;
        }
        

        if(auto){
            if(type != "activequickselect"){
                if(data.value != -1){
                    float r = (now - shineTime) / shineTerm;
                    if(r > 1f) {
                        r = 1f;
                        shineTime = now;
                    }
                    this.SetOutlineAlpha(r);
                }
            }
        }


        if(data.value == -1){
            if(icon.gameObject.activeSelf) icon.gameObject.SetActive(false);
            if(cover.gameObject.activeSelf) cover.gameObject.SetActive(false);
            if(textTime.gameObject.activeSelf) textTime.gameObject.SetActive(false);
            auto = false;
        }
        else{
            if(!icon.gameObject.activeSelf) icon.gameObject.SetActive(true);
            if(!cover.gameObject.activeSelf) cover.gameObject.SetActive(true);
            if(!textTime.gameObject.activeSelf) textTime.gameObject.SetActive(true);
        }


        if(icon.gameObject.activeSelf){
            if(data.type=="active") {
                this.CooltimeCheck();
            }
        }
        
    }

    public void CooltimeCheck(){
        var now = Time.time * 1000;
        var skill = DB_Active.Entity(data.value);

        this.icon.sprite = skill.icon;

        if(data.value>=Global.player.active.Count){
            Global.data.quickslot[no].value = -1;
            Global.controller.SetQuickslotAuto(no,false,this.preset);
            Global.data.SaveDicAdd("quickslot");
            return;
        }

        if(this.needSp>0){
            if(Global.player.sp>=this.needSp){
                this.needSp = 0;
                spCover.SetActive(false);
            }
        }
        else{
            if(spCover.activeSelf) spCover.SetActive(false);
        }
        
        ActiveDC activeDC = Global.player.active[data.value];

        if(activeDC.remainCoolTime>0){
            if(!cover.gameObject.activeSelf) cover.gameObject.SetActive(true);
            if(!textTime.gameObject.activeSelf) textTime.gameObject.SetActive(true);

            rate = 1f-(now - activeDC.usedTime)/activeDC.remainCoolTime;
            if(rate<=0) {
                rate=0f;
                activeDC.remainCoolTime=0;
                activeDC.usedTime=0;
                
                transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
                    transform.DOScale(new Vector3(1f,1f,1f),0.6f).SetEase(Ease.OutElastic);
                });
            }
            else{
                float time = activeDC.remainCoolTime - (now - activeDC.usedTime);
                time = time/1000f;
                if(time>=10f) textTime.text = time.ToString("N0");
                else textTime.text = time.ToString("N1");
            }

            cover.sizeDelta = new Vector2(150,172*(rate));
        }
        else{
            if(cover.gameObject.activeSelf) cover.gameObject.SetActive(false);
            if(textTime.gameObject.activeSelf) textTime.gameObject.SetActive(false);
            rate=0f; 
        }
    }

    private void SetOutlineAlpha(float value){
        var outlineColor = this.outline.color;
        this.outline.color = new Color(outlineColor.r,outlineColor.g,outlineColor.b,value);
    }
    public void ExecuteSlot(){
        if(Global.data.level < unlockLevel){
            Global.controller.SmallNotice("not_enough_level");
            return;
        }
        if(data.value == -1){
            auto = false;
            return;
        }
        ErrMsg err = Global.player.UseActive(data.value);
        this.CooltimeCheck();
        if(err != null){
            if(!auto) Global.controller.SmallNotice(err.msg);
            if(err.msg=="not_enough_sp"){
                this.needSp = err.value;
                spCover.SetActive(true);
            }
        }
    }
    public int DataNo(){
        return (this.preset*Calc.QuickslotMax) + no;
    }
    public override void Execute()
    {
        if(no == -1) return;
        if(Global.data.level < unlockLevel){
            Global.controller.SmallNotice("not_enough_level");
            return;
        }
        
        if(type == "activequickselect"){
            bool confirm = true;

            if(confirm){
                Global.data.quickslot[this.DataNo()].type = "active";

                int activeNo = transform.parent.parent.parent.gameObject.GetComponent<QuickSelectPopup>().activeNo;

                if(data.value != -1){
                    ActiveDC activeDC = Global.player.active[data.value];
                    //남은 쿨타임 재계산
                    float now = Time.time * 1000;
                    activeDC.remainCoolTime = activeDC.remainCoolTime - (now - activeDC.usedTime);
                    activeDC.usedTime = now;
                    if(activeDC.remainCoolTime<=0){
                        activeDC.remainCoolTime=0;
                        activeDC.usedTime=0;
                    }
                    Global.player.active[activeNo].remainCoolTime = Global.player.active[activeNo].remainCoolTime - (now - Global.player.active[activeNo].usedTime);
                    Global.player.active[activeNo].usedTime = now;
                    if(Global.player.active[activeNo].remainCoolTime<=0){
                        Global.player.active[activeNo].remainCoolTime=0;
                        Global.player.active[activeNo].usedTime=0;
                    }
                    if(activeDC.remainCoolTime>Global.player.active[activeNo].remainCoolTime)
                    {
                        Global.player.active[activeNo].remainCoolTime=activeDC.remainCoolTime;
                        Global.player.active[activeNo].usedTime=activeDC.usedTime;
                    }
                    
                }

                //같은게 있으면 정리
                for(int i=(this.preset*Calc.QuickslotMax);i<(this.preset*Calc.QuickslotMax)+Calc.QuickslotMax;i++){
                    if(i!=this.DataNo()){
                        if(Global.data.quickslot[i].value == activeNo){
                            Global.data.quickslot[i].value = -1;
                        }
                    }
                }
                Global.data.quickslot[this.DataNo()].value = activeNo;

                Global.controller.SetQuickslotAuto(no,true,this.preset);

                Global.controller.RefreshQuickslot();
                
                Global.data.SaveDicAdd("quickslot");
            }
            
        }
        else{
            if(data.value != -1){
                if(controller!=null){
                    if(controller.Auto){
                        Auto = !auto;
                        return;
                    }
                }
                if(rate!=0f){
                    Global.controller.SmallNotice("deny_from_cooltime");
                    return;
                }
                if(data.type=="active") {

                    this.ExecuteSlot();
                }
            }
        }

        refresh = true;
    }
}
