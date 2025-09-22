using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class Controller : MonoBehaviour
{

    //임시
    public GameObject aircraft;

    
    [SerializeField]
    private NetworkLoadWindow loadWindow; 
    public NetworkLoadWindow LoadWindow{
        get{
            return loadWindow;
        }
    }

    [SerializeField]
    private MissionTimer timer;
    public MissionTimer Timer{
        get{
            return timer;
        }
    }
    [SerializeField]
    private WaveCounter wave;
    public WaveCounter Wave{
        get{
            return wave;
        }
    }

    [SerializeField]
    private PlayerName playerName;
    public PlayerName PlayerName{
        get{
            return playerName;
        }
    }

    [SerializeField]
    private TutorialButton tutorialButton;
    public TutorialButton TutorialButton{
        get{
            return tutorialButton;
        }
    }

    [SerializeField]
    private ModifyNameButton modifyNameButton;

    [SerializeField]
    private GameObject clearingPopup;
    public GameObject ClearingPopup{
        get{
            return clearingPopup;
        }
    }

    [SerializeField]
    private GameObject lightRewardP;
    public GameObject LightRewardP{
        get{
            return lightRewardP;
        }
    }

    [SerializeField]
    private GameObject sleepModeWindow,newAttendancePopup;

    [SerializeField]
    private GameObject bossIcon;

    [SerializeField]
    private TMPro.TextMeshProUGUI ammoText;
    private int ammo=0;

    private Monster boss;
    public Monster Boss{
        get{
            return boss;
        }
        set{
            boss = value;
        }
    }
    [SerializeField]
    private PvpCountDown pvpCountDown;
    public PvpCountDown PvpCountDown{
        get{
            return pvpCountDown;
        }
    }

    [SerializeField]
    private GameObject nickname;
    public GameObject Nickname{
        get{
            return nickname;
        }
    }

    [SerializeField]
    private GameObject gaugeForPvp;
    public GameObject GaugeForPvp{
        get{
            return gaugeForPvp;
        }
    }
    [SerializeField]
    private UIStatus p1status,p2status;
    public UIStatus P2status{
        get{
            return p2status;
        }
    }

    private Player p2ForPvp;
    public Player P2ForPvp{
        get{
            return p2ForPvp;
        }
        set{
            p2ForPvp = value;
        }
    }

    [SerializeField]
    private Text p1Name,p2Name;
    public Text P1Name{
        get{
            return p1Name;
        }
    }
    public Text P2Name{
        get{
            return p2Name;
        }
    }

    
    [SerializeField]
    private LocalizeStringEvent p1Score,p2Score;
    public LocalizeStringEvent P1Score{
        get{
            return p1Score;
        }
    }
    public LocalizeStringEvent P2Score{
        get{
            return p2Score;
        }
    }

    [SerializeField]
    private QuickPreset quickslotPreset;
    public QuickPreset QuickslotPreset{
        get{
            return quickslotPreset;
        }
    }

    private ConfirmPopup nowConfirmPopup = null;
    private bool onExit = false;
    
    [SerializeField]
    private NoticePopupInLoad noticePopup;

    [SerializeField]
    private BreakthroughModeButton breakthroughModeButton;

    private bool breakthroughMode = false;
    public bool BreakthroughMode{
        get{
            return breakthroughMode;
        }
        set{
            breakthroughMode = value;
        }
    }

    [SerializeField]
    private LocalizeStringEvent mapName;

    [SerializeField]
    private TMPro.TextMeshProUGUI chatButtonText;
    [SerializeField]
    private ChatWindow chatWindow;

    private MapManager mapManager;
    public MapManager MapManager{
        get{
            return mapManager;
        }
        set{
            mapManager = value;
        }
    }

    public VariableJoystick variableJoystick;
    private float move_tick;

    [SerializeField]
    private bool auto = true;
    public bool Auto{
        get{
            return auto;
        }
        set{
            auto = value;
        }
    }

    private float secTick = 0f;

    private float windowTIme;

    private Canvas canvas;

    [SerializeField]
    private GameObject chatButton,mapNotice,deathNotice,smallNotice,resultPopup,confirmPopup;

    [SerializeField]
    private SetNicknamePopup nicknamePopup;
    [SerializeField]
    private SetStylePopup stylePopup;
    [SerializeField]
    private SetGenderPopup genderPopup;
    
    public List<SmallNotice> smallNoticeList;

    public UIStatus status;


    [SerializeField]
    private Camera mainCam;
    
    [SerializeField]
    private GameObject attackButton,autoButton,inventoryButton,homeButton;
    public GameObject InventoryButton{
        get{return inventoryButton;}
    }

    private RectTransform rectTransform;
    public RectTransform RectTransform{
        get{return rectTransform;}
    }
    

    [SerializeField]
    private WealthBox goldBox,diaBox;
    public WealthBox GoldBox{
        get{return goldBox;}
    }
    public WealthBox DiaBox{
        get{return diaBox;}
    }

    [SerializeField]
    private GameObject aim;

    [SerializeField]
    private Player scriptPlayer;
    private long _hp;

    [SerializeField]
    private MoveWindow moveWindow;
    
    [SerializeField]
    private QuickSlotButton[] quickslots;

    [SerializeField]
    private GameObject[] hideOnMission;
    

    private bool sleepMode = false;
    public bool SleepMode{
        get{ return sleepMode; }
    }

    [SerializeField]
    private RectTransform[] windows;
    public string openWindow;

    private int LRPcount = 0;
    public int LRPCount{
        get{return LRPcount;}
        set{LRPcount = value;}
    }

    [System.Serializable]
    public class ImageDic : CustomDic.SerializableDictionary<int, Sprite>
    {

    }

    public ImageDic wealthIconList;

    [System.Serializable]
    public class gameObjectDic : CustomDic.SerializableDictionary<string, GameObject>
    {

    }

    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
   
    public gameObjectDic prefabList;

    [System.Serializable]
    public class mainMenuButtonDic : CustomDic.SerializableDictionary<string, MainmenuButton>
    {

    }

    [SerializeField]
    private Equip recEquip;
    private GameObject recEquipPopup = null;

    public mainMenuButtonDic mainMenuButtonList;

    private float minTick = 0f;

    private int exitTryCnt = 0;
    private float exitTryTime = 0f;

    private bool reloading = false;
    // Start is called before the first frame update
    void Start()
    {
        this.move_tick = Time.time * 1000;

        rectTransform = GetComponent<RectTransform>();
        

        this._hp = this.scriptPlayer.hp;


        this.minTick = Time.time * 1000;
        this.secTick = Time.time * 1000;
        
        this.canvas = this.GetComponent<Canvas>();

        this.mainCam = GameObject.Find("MainCamera").GetComponent<Camera>();
        

    }
    #if UNITY_ANDROID
    void Update(){
        if (Input.GetKeyDown(KeyCode.Escape))
        {//종료 시도시
            
            this.exitTryCnt++;
            if(this.exitTryCnt>=3){
                if(!this.onExit){
                    loadWindow.Appear();
                    Global.data.SaveDicAddAll(true,()=>{
                        loadWindow.Disappear();
                        Application.Quit();
                    });
                    this.onExit = true;
                }
            }
            else if(this.exitTryCnt>=2){
                this.SmallNotice("exit_try_notice");
            }
            this.exitTryTime = Time.time;
        }

        if(this.exitTryTime!=0f){
            if(Time.time - this.exitTryTime > 3f){
                this.exitTryCnt = 0;
                this.exitTryTime = 0f;
            }
        }
    }
    #endif
    // Update is called once per frame
    void OnGUI()
    {
        
        float now = Time.time * 1000;
        //윈도우조작
        float width = rectTransform.rect.width;
        foreach(RectTransform window in this.windows){
            if(window.gameObject.name == this.openWindow){
                float prog = (now-this.windowTIme)/600f;
                if(prog>=1f) prog = 1f;
                if(window.gameObject.activeSelf==false) window.gameObject.SetActive(true);

                prog = EasingFunctions.callName("easeOutExpo",width*0.5f,0f,prog);
                window.anchoredPosition  = new Vector3(prog,0f,0f);

                Global.mainCamera.x = Global.mainCamera.WorldWidth/40f - (Global.mainCamera.WorldWidth/40f*(prog/(width*0.5f)));

            }
            else
            {
                float prog = (now-this.windowTIme)/600f;

                if(prog<=1f){

                    prog = EasingFunctions.callName("easeOutExpo",0f,width*0.5f,prog);
                    window.anchoredPosition  = new Vector3(prog,0f,0f);
                    
                    
                    if(this.openWindow=="")
                       Global.mainCamera.x = Global.mainCamera.WorldWidth/40f - (Global.mainCamera.WorldWidth/40f*(prog/(width*0.5f)));

                }
                else
                {
                    if(window.gameObject.activeSelf==true) window.gameObject.SetActive(false);
                    
                    if(this.openWindow=="")
                       Global.mainCamera.x = 0f;
                }
            }
        }

        if(this.status.gameObject.activeSelf){
            this.status.hp = this.scriptPlayer.hp;
            this.status.maxHp = Calc.ResultStat(this.scriptPlayer.rStat,"mhp");
            
            this.status.sp = this.scriptPlayer.sp;
            this.status.maxSp = (int)Calc.ResultStat(this.scriptPlayer.rStat,"msp");
        }
        if(this.gaugeForPvp.activeSelf){
            this.p1status.hp = this.scriptPlayer.hp;
            this.p1status.maxHp = Calc.ResultStat(this.scriptPlayer.rStat,"mhp");
            
            this.p1status.sp = this.scriptPlayer.sp;
            this.p1status.maxSp = (int)Calc.ResultStat(this.scriptPlayer.rStat,"msp");

            if(this.p2ForPvp!=null){
                this.p2status.hp = this.p2ForPvp.hp;
                this.p2status.maxHp = Calc.ResultStat(this.p2ForPvp.rStat,"mhp");
                
                this.p2status.sp = this.p2ForPvp.sp;
                this.p2status.maxSp = (int)Calc.ResultStat(this.p2ForPvp.rStat,"msp");
            }
            
        }


        if(Global.pause) return;

        if(now - this.secTick > 1000f){ //초당 1회 실행
            //추천장비확인
            if(Global.data.recHighOn==1){
                for(int i=0;i<this.recEquip.Count;i++){
                    if(this.recEquip[i] != -1){
                        if(this.recEquip[i] != Global.data.equip[i]){
                            if(this.ShowHigherEquipPopup(this.recEquip[i])){
                                this.recEquip[i] = -1;
                            }
                        }
                        else{
                            this.recEquip[i] = -1;
                        }
                    }
                    
                }
            }
            
                
            this.secTick = now;
        }

    
        if(this.scriptPlayer.hp<=0){
            if(mapManager!=null) {
                if(mapManager.Mission){
                    Global.player.SetStatus("death",true);
                    if(!mapManager.MissionEnded)
                        mapManager._MissionEnd("failed");
                }
                else if(!Global.data.map[mapManager.mapNo].clear){
                    Global.player.SetStatus("death",true);
                    mapManager._Clearing("failed");
                }
                else deathNotice.GetComponent<DeathNotice>().go();
            }
            else deathNotice.GetComponent<DeathNotice>().go();
        }
        else {
            if(this._hp != this.scriptPlayer.hp){
                if(this._hp > this.scriptPlayer.hp) deathNotice.GetComponent<DeathNotice>().hit();
                this._hp = this.scriptPlayer.hp;
            }
        }

        
        //플레이어 조작 관련
        if(this.scriptPlayer!=null){

            //ammo텍스트
            if(this.scriptPlayer.UsingActive == 100){
                this.ammoText.text = "RELOAD";
                if(!this.reloading){
                    this.reloading = true;
                    this.Reloading();
                }
            }
            else if((this.scriptPlayer.AmmoNow != this.ammo)||(this.scriptPlayer.AmmoNow == 0 && this.ammo == 0)){
                if(this.reloading)
                    this.reloading = false;
                
                if(this.scriptPlayer.Ammo==0){
                    this.ammo = 0;
                    this.ammoText.text = "∞";
                }
                else{
                    this.ammo = this.scriptPlayer.AmmoNow;
                    this.ammoText.text = "<sprite=13>"+this.ammo+"/"+(this.scriptPlayer.Ammo + this.scriptPlayer.rStat.moreAmmo);
                }
            }
            
            float jx = variableJoystick.Direction.x;
            float jy = variableJoystick.Direction.y;


            float m = (this.scriptPlayer.rStat.moveSpeed*Time.deltaTime);


            //오토일 경우
            if(this.auto){
 
                if(!this.scriptPlayer.FixedTarget)
                {
                    GameObject[] zList = GameObject.FindGameObjectsWithTag("Monster");
                    float minRange = 999999999f;
                    GameObject target = null;
                    foreach(GameObject zom in zList){
                        if(zom.GetComponent<Actor>().hp>0){
                            float dist = Vector3.Distance(this.scriptPlayer.transform.position,zom.transform.position);
                            if(dist<minRange){
                                minRange = dist;
                                target = zom;
                            }
                        }
                    }
                    
                    
                    if(target!=null){
                        if(this.scriptPlayer.target==null){
                            this.scriptPlayer.target = target;
                            float maxRange = this.scriptPlayer.attackRange;
                            if(maxRange<120f) maxRange = 120f;
                            if(minRange < maxRange)
                                this.scriptPlayer.FixedTarget = true;
                        }
                        else{

                            this.scriptPlayer.target = target;
                            float maxRange = this.scriptPlayer.attackRange;
                            if(maxRange<120f) maxRange = 120f;
                            if(minRange < maxRange)
                                this.scriptPlayer.FixedTarget = true;
                        }
                    }
                }
                   

                //퀵슬롯 자동 사용
                if(this.scriptPlayer.UsingActive == -1){
                    if(this.scriptPlayer.target!=null)
                    {
                        int i = 0;
                        foreach(var quickslot in quickslots){
                            if(quickslot.Auto && quickslot.Rate==0f){
                                quickslot.ExecuteSlot();
                                break;

                            }
                        }
                    }
                    
                }
                
                
            }

            //조이스틱
            if(jx!=0 || jy!=0){
                this.scriptPlayer.forcedMove=true;
                this.scriptPlayer.SetDpos(jx,jy);
            }
            else {
                this.scriptPlayer.forcedMove=false;
            }

            this.move_tick = now;
        }


        //보스 아이콘
        if(this.boss!=null){
            if(this.bossIcon.activeSelf==false) this.bossIcon.SetActive(true);
            if(!this.sleepMode) //절전모드 아닐 경우
            {
                Vector2 pos = Camera.main.WorldToScreenPoint(this.boss.GetCastingBarPosition());
                this.bossIcon.transform.position = pos;
            }
            
        }
        else{
            if(this.bossIcon.activeSelf==true) this.bossIcon.SetActive(false);
        }

        //분당 1회 실행
        if(now - this.minTick >= 60000f){
            Global.data.QuestCheckByNo(9);
            this.minTick = now;
            if(Global.data.OfflineReward){
                Global.data.PlayerSetWealth(77,Global.data.Timestamp());
                Global.data.SaveDicAdd("wealth");
            }
        }

        //돌파모드 관련

        //닉네임 수정 버튼
        if(Global.data.wealth.cNick<=0){
            if(this.modifyNameButton.gameObject.activeSelf)
                this.modifyNameButton.gameObject.SetActive(false);
        }
        else{
            if(!this.modifyNameButton.gameObject.activeSelf)
                this.modifyNameButton.gameObject.SetActive(true);
        }
       
    }

    public void SetHideOnMission(bool on){
        for(int i=0;i<this.hideOnMission.Length;i++){
            this.hideOnMission[i].SetActive(on);
        }
        this.homeButton.SetActive(!on);
    }

    public void Reloading(){
        this.ammoText.transform.DOScale(new Vector3(1.1f,1.1f,1.1f),0f).OnComplete(()=>{
            this.ammoText.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                if(this.reloading) this.Reloading();
            });
        });
    }

    public void GetMessage(string msg){
        chatButton.transform.DOScale(new Vector3(1.1f,1.1f,1.1f),0f).OnComplete(()=>{
            chatButton.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
            });
        });
        string[] message = msg.Split('_');
        if(message.Length>1){
            this.chatButtonText.text = message[0]+" : "+message[2];
            chatWindow.AddMessage(message);
        }else{
            this.chatButtonText.text = message[0];
            chatWindow.AddMessage(message[0]);
        }
        
    }

    public void ShowCombatAlert(long bValue,long nValue){
        GameObject n = Instantiate(this.prefabList["CombatPopup"], new Vector3(0,0,0), Quaternion.identity,this.transform);

        CombatPopup popup = n.GetComponent<CombatPopup>();
        popup.nValue = nValue;
        popup.bValue = bValue;

    }

    public void ShowNicknameInput(string error){
        this.nicknamePopup.gameObject.SetActive(true);
        if(error!="") this.nicknamePopup.ErrorMessage = error;
    }

    public void ShowStylePopup(){
        this.stylePopup.gameObject.SetActive(true);
    }

    public void ShowGenderPopup(){
        this.genderPopup.gameObject.SetActive(true);
    }

    public bool ShowHigherEquipPopup(int itemNo){
        if(this.recEquipPopup==null){
            GameObject n = Instantiate(this.prefabList["EquipPopup"], new Vector3(0,0,0), Quaternion.identity,this.transform);

            HigherEquipPopup popup = n.GetComponent<HigherEquipPopup>();
            popup.ItemNo = itemNo;
            this.recEquipPopup = n;
            return true;
        }
        return false;
        
    }

    public void MapNotice(string name){
        MapNotice(name,true);
    }
    public void MapNotice(string name,bool local){
        GameObject n = Instantiate(this.mapNotice, new Vector3(0,0,0), Quaternion.identity);

        MapNotice mapNotice = n.GetComponent<MapNotice>();

        n.transform.parent = transform;
        n.transform.localScale = new Vector3(1, 1, 1);
        n.transform.localPosition = new Vector3(0,250,0);
        mapNotice.name = name;
        mapNotice.localize = local;

        //맵네임
        if(local){
            this.mapName.StringReference.SetReference("MapName", name);
            this.mapName.RefreshString();
        }
        else{
            this.mapName.GetComponent<Text>().text = name;
        }
       
    }

    public void newAttendancePopupOn(){
        if(Global.data.GetDailyOnCreateTime()>=20231115)
        foreach(int check in Global.data.pass["newAttendance"].check){
            if(check<2){
                this.newAttendancePopup.SetActive(true);
                break;
            }
        }
    }

    public void SetSleepMode(bool on){
        if(on){
            this.sleepModeWindow.SetActive(true);
            this.canvas.enabled = false;
            this.mainCam.enabled = false;
            this.sleepMode = true;
        }
        else{
            this.sleepModeWindow.SetActive(false);
            this.canvas.enabled = true;
            this.mainCam.enabled = true;
            this.sleepMode = false;
        }
    }

    public Transform CurrentWindow(){
        foreach(RectTransform window in this.windows){
            if(window.gameObject.name == this.openWindow){
                return window.gameObject.transform;
            }
        }
        return this.transform;
    }

    public SmallNotice SmallNotice(string content){
        return this.SmallNotice(content,new[] {new{}},false);
    }
    public SmallNotice SmallNotice(string content,IList<object> values){
        return this.SmallNotice(content,values,false);
    }
    public SmallNotice SmallNotice(string content,bool directly){
        return this.SmallNotice(content,new[] {new{}},directly);
    }
    public SmallNotice SmallNotice(string content,IList<object> values,bool directly){

        SmallNotice n = Global.poolManager.GetObject("SmallNotice").GetComponent<SmallNotice>();

       
        n.transform.SetParent(transform);
        n.transform.localScale = new Vector3(1, 1, 1);
        n.transform.localPosition = new Vector3(0,-350,0);
        n.content = content;
        n.value = values;
        n.directly = directly;

        n.Init();

        this.smallNoticeList.RemoveAll(item => !item.gameObject.activeSelf);
        

        foreach(var row in this.smallNoticeList){
            row.Up();
        }

        this.smallNoticeList.Add(n);
        return n;
    }

    public ConfirmPopup Confirm(string key){
        if(nowConfirmPopup==null){
            GameObject n = Instantiate(this.confirmPopup, new Vector3(0,0,0), Quaternion.identity,transform);
            ConfirmPopup confirmPopup = n.GetComponent<ConfirmPopup>();
            confirmPopup.SetContent(key);
            nowConfirmPopup = confirmPopup;
        }
        return nowConfirmPopup;
    }

    public void NoticeAndExit(string content){
        Global.pause = true;
        if(Global.connection != null) Global.connection.on = false;
        this.noticePopup.Appear();
        if(content == "old_version")
            this.noticePopup.Set(content,false,false,true);
        else
            this.noticePopup.Set(content,true);
    }

                
    public void SmallExplainPopup(string content){
        SmallExplainPopup(new Vector2(0f,0f),content);
    }
    public void SmallExplainPopup(Vector2 pos, string content){
        GameObject n = Instantiate(this.prefabList["SmallExplainPopup"], new Vector3(0,0,0), Quaternion.identity,transform);
        SmallExplainPopup popup = n.GetComponent<SmallExplainPopup>();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform,pos,null,out pos);
        
        popup.Pos = pos;
        popup.Content = content;

    }

    public void WindowOnOff(string name){
        if(this.openWindow=="Summon Window"){//소환중일 경우
            GameObject summonWindow = GameObject.Find("Summon Window");
            if(summonWindow.GetComponent<SummonWindow>().summoning) return;
        }
        if(this.openWindow=="Status Window"){//상태창은 디테일 끄기
            if(this.openWindow != name){
                StatusWindow statusWindow = GameObject.Find("Status Window").GetComponent<StatusWindow>();
                statusWindow.Refresh(false);
            }
            
        }

        if(this.openWindow == name) {
            if(this.openWindow != ""){
                this.windowTIme = Time.time * 1000;
                this.openWindow = "";
            }
        }
        else {
            this.windowTIme = Time.time * 1000;
            this.openWindow = name;
        }

        if(this.openWindow == ""){  //스크린 및 팝업 제거
            GameObject[] sList = GameObject.FindGameObjectsWithTag("Screen");
            foreach(GameObject screen in sList){
                screen.SetActive(false);
            }

            GameObject[] pList = GameObject.FindGameObjectsWithTag("LightPopup");
            foreach(GameObject popup in pList){
                Destroy(popup);
            }
        }
    }


    public void SetPlayerAuto(bool status){
        if(this.scriptPlayer!=null){

            if(status && !this.scriptPlayer.attack) //어택이랑 연동
                this.attackButton.GetComponent<ButtonAnimation>().OnPointerClick(null);
            if(!status && this.scriptPlayer.attack) 
                this.attackButton.GetComponent<ButtonAnimation>().OnPointerClick(null);


            //퀵슬롯 자동
            foreach(var quickslot in quickslots){
                quickslot.Auto = status;
            }
            
            
        }

    }

    public void SetQuickslotAuto(int no,bool status,int preset = 0){
        if(preset == quickslots[no].Preset){
            quickslots[no].Auto = status;
            quickslots[no].Refresh = true;
        }
    }
    public void RefreshQuickslot(){
        foreach(var quickslot in quickslots){
            quickslot.Refresh = true;
        }
    }
    //             else
            

    public bool GetBulb(string name){
        if(mainMenuButtonList.ContainsKey(name)){
            return mainMenuButtonList[name].GetBulb();
        }
        return false;
    }
    public void SetBulb(string name, bool on){
        if(mainMenuButtonList.ContainsKey(name)){
            mainMenuButtonList[name].SetBulb(on);
        }
    }

    public void SetPlayerAttack(bool status){
        if(this.scriptPlayer!=null){
            
            this.scriptPlayer.attack = status;
        }
    }

    public void RefreshRecommendEquip(){
        for(int i=0;i<Global.data.equip.Count;i++){
            if(Global.data.equip[i] != -1){
                DB_Item item = DB_Item.Entity(Global.data.equip[i]);
                if(item.type == "weapon"){
                    List<DB_Item> list = DB_Item.GetEntitiesByKeySubType(item.subType);
                    for(int x=0;x<list.Count;x++){
                        if(Global.data.item[list[x].no].count>0){
                            //갖고 있는 것만
                            if(list[x].grade>item.grade){
                                    this.recEquip[i] = list[x].no;
                            }
                            else if(list[x].grade==item.grade){
                                if(list[x].level>item.level){
                                    this.recEquip[i] = list[x].no;
                                }
                            }
                        }
                        
                    }
                }
                else{
                    List<DB_Item> list = DB_Item.GetEntitiesByKeyType(item.type);
                    for(int x=0;x<list.Count;x++){
                        if(Global.data.item[list[x].no].count>0){
                            //갖고 있는 것만
                            if(list[x].grade>item.grade){
                                    this.recEquip[i] = list[x].no;
                            }
                            else if(list[x].grade==item.grade){
                                if(list[x].level>item.level){
                                    this.recEquip[i] = list[x].no;
                                }
                            }
                        }
                        
                    }
                }
            }
        }

    }

    public void LoadedData(){
        moveWindow.Reposition();
        this.aim.SetActive(true);
        this.scriptPlayer.gameObject.SetActive(true);
        for(int i=0;i<Global.data.pet.Count;i++){
            if(Global.data.pet[i].equip){
                var pet = DB_Pet.Entity(i);
                GameObject petObject = Instantiate(pet.prefab, this.scriptPlayer.transform.position, Quaternion.identity);
                petObject.GetComponent<Minion>().Owner = this.scriptPlayer.gameObject;
            }
        }   //펫 있으면 만들어주기

        //추천장비리뉴얼
        this.recEquip = new Equip();
        for(int i=0;i<this.recEquip.Count;i++){
            this.recEquip[i] = -1;
        }
    }
    public void BreakthroughModeOff(){
        if(this.breakthroughModeButton.toggleStatus){
            this.breakthroughModeButton.OnPointerClick(null);
        }
    }

    public void Reposition(){
        moveWindow.Reposition();
    }

    public void MissionEnd(string type,string result,int level){
        Global.pause = true;
        GameObject n = Instantiate(this.resultPopup, new Vector3(0,0,0), Quaternion.identity,this.transform);
        n.GetComponent<ResultPopup>().Set(type,result,level);
        n.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
    }
}
