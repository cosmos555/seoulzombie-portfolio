using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Purchasing;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using Newtonsoft.Json;
using UnityEngine.XR;
using TMPro;
using Firebase;
using Firebase.Analytics;

public class Data : MonoBehaviour, IStoreListener
{
    // 시간 관련 상수
    private const float SECONDS_PER_HOUR = 3600f; // 1시간 당 초

    // PVP 관련 상수
    private const int PVP_BASE_SCORE = 1000; // PVP 기본 점수

    // 및 상수
    private const int UNLIMITED_VALUE = 999999999; // 무제한 값
    private const int NICKNAME_MIN_RANGE = 100000; // 닉네임 범위 최소값
    private const int NICKNAME_MAX_RANGE = 999999; // 닉네임 범위 최대값
    private const float PRICE_MULTIPLIER = 1000f; // 가격 배수
    public Wealth wealth;
    private WealthCrypto wealthCrypto = new WealthCrypto();
    public Stat stat;
    public Stat addedStat;

    public bool inEditor = true;

    private float serverSyncTime = 0f;

    
    [SerializeField]
    private DataLoader dataLoader;

    private float diaReportTime = 0;

    public int CLcount = 0;

    private bool canSave = true;

    public bool searchBreak = false;

    [System.Serializable]
    public class ShopDic : CustomDic.SerializableDictionary<string, int>
    {

    }
    [System.Serializable]
    public class PassDic : CustomDic.SerializableDictionary<string, PassDC>
    {

    }
    [SerializeField]
    private int mapNo = 0;       //-1은 미션
    public int MapNo{
        get{
            return mapNo;
        }
        set{
            if(mapNo != -1){
                mapNoBefore = mapNo;
            }
            mapNo = value;
        }
    }
    public int mapNoBefore = 0;
    public int level = 1;       //보기용
    private int _level = 1;
    public string nickname = "";
    public List<Item> item;
    public List<Map> map;
    public List<ActiveDC> active;
    public List<PassiveDC> passive;
    public List<QuickSlotDC> quickslot;
    public List<PetDC> pet;
    public List<QuestDC> quest;
    public List<SkinDC> skin;
    public List<CollectionDC> collection;

    public ShopDic shop;
    public PassDic pass;
    public PickupDC[] pickup;
    public UserOption option;

    public bool loaded = false;
    public bool dataLoaded = false;
    public bool guest = true;

    public int myRank = 0;

    private bool offlineReward = false;
    public bool OfflineReward{
        get{
            return offlineReward;
        }
        set{
            offlineReward = value;
        }
    }

    public StickerData stickerData;
    public Idle1Data idle1Data;
    public ItemIconData itemIcon;
    
    private System.DateTime now;
    private int serverTimeDiff = 0;
    private float serverTime=0f;

    private int secTick;

    [SerializeField]
    private string[] dicList = new string[]{"active","stat","addedStat","equip","equipSkin","item","map","pet","quest","quickslot","wealth","skin","collection","passive","shop","pass","option"};

    private string[] loadList = new string[]{"wealth","quickslot","active","item","map","pet","quest","skin","collection","passive","sticker","idle1Image","shop","pass","option"};
    private int loadCnt = 0;
    private int loadProg = 0;

    private Dictionary<string, int> shopRefTimes = new Dictionary<string, int>();
    public Dictionary<string, int> ShopRefTimes{
        get{
            return shopRefTimes;
        }
    }

    private float saveTime = 0f;
    private int saveTerm = 10;

    private Dictionary<string, bool> saveDic = new Dictionary<string, bool>();

    public Equip equip;
    public Equip equipSkin;


    [System.Serializable]
    private class CustomProduct{
        public string type;
        public int value;
        public int count;
    }

    public int dmgTxtOn;
    public int goldTxtOn;
    public int expTxtOn;

    public int recHighOn;

    public long combatValue = 0;


    public float HealCondition = 0.7f;
    
    private bool fullSave = false;
    private int saveCnt = 0;
    public delegate void saveFunc();
    public saveFunc saveCallback;

    public delegate void func(List<PlayerLeaderboardEntry> leaderboard);

    public delegate void UserDataCallback(GetUserDataResult result);


    [System.Serializable]
    public class CatalogDic : CustomDic.SerializableDictionary<string, CatalogItem>
    {

    }
    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    private CatalogDic Catalog;


    [SerializeField]
    private Chat chat;

    // The Unity Purchasing system
    private static IStoreController m_StoreController;
    private IExtensionProvider m_ExtensionProvider;


    private string playfabCharId = null;
    public string PlayfabCharId{
        get{
            return playfabCharId;
        }
    }

    void Start()
    {
        Calc.SetLocale();//언어 설정
        //스텟 초기값
        this.stat.att = 10;
        this.stat.mhp = 100;
        this.stat.msp = 100;
        this.stat.sat = 10;
        this.stat.cat = 20;
        this.stat.def = 1;
        this.stat.rsp = 10;
        this.stat.rhp = 5;
        this.stat.moveSpeed = 50;
        this.stat.criticalRate = 0.05f; //초기 치명타 확률

        //어플리케이션 초기 값
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = 30;

        this.secTick = 0;

        
        this.dmgTxtOn = PlayerPrefs.GetInt("dmgTxtOn",1);
        this.goldTxtOn = PlayerPrefs.GetInt("goldTxtOn",1);
        this.expTxtOn = PlayerPrefs.GetInt("expTxtOn",1);
        
        this.recHighOn = PlayerPrefs.GetInt("recHighOn",1);


        this.now = DateTime.Now.ToLocalTime();


        //         //entity.Set<string>("sticker","Assets/ImageFile/Sticker/"+(no+1)+".asset");

    }
    public void Data_Load(){
        Global.data = GetComponent<Data>();

        
        this.wealthCrypto.SetCrypto(this.wealth);

        loaded = true;
    }


    public bool LoadDatabase(string name){
        
        bool confirm = false;
        float rate = (float)loadCnt/(float)loadList.Length;
        int _loadCnt = 0;
        switch(name){
            case "wealth":
            //초기재화
                this.wealth.cNick = 1;
                confirm = true;
            break;
            case "quickslot":
                //퀵슬롯 기본값
                for(int x=0;x<18;x++){
                    QuickSlotDC temp = new QuickSlotDC();
                    temp.no = x;
                    this.quickslot.Add(temp);
                }
                confirm = true;
            break;
            case "active":
                DB_Active.ForEachEntity(
                    entity => 
                    {
                        if(entity.open){
                            ActiveDC temp = new ActiveDC();
                            temp.no = entity.no;
                            temp.count=0;
                            temp.upgrade=0;
                            this.active.Add(temp);
                        }
                    }
                );
                confirm = true;
            break;
            case "item":
                DB_Item.ForEachEntity(
                    entity => 
                    {
                        Item temp = new Item();
                        temp.no=entity.no;
                        temp.type=entity.type;
                        temp.count=0;
                        temp.upgrade=0;
                        this.item.Add(temp);

                        
                    }
                );
                confirm = true;
            break;
            case "map":
                DB_Map.ForEachEntity(
                    entity => 
                    {
                        if(entity.open){
                            Map temp = new Map();
                            temp.no = entity.no;
                            temp.count = 0;
                            temp.open = false;
                            if(temp.no < 1) {
                                temp.open = true;
                                temp.clear = true;
                            }
                            this.map.Add(temp);
                        }
                        
                    }
                );
                confirm = true;
            break;
            case "pet":
                DB_Pet.ForEachEntity(
                    entity => 
                    {
                        PetDC temp = new PetDC();
                        temp.no = entity.no;
                        temp.stat = new List<StatPair>();
                        for(int i=0;i<entity.statCount;i++)
                            temp.stat.Add(new StatPair());
                        
                        this.pet.Add(temp);

                    }
                );
                confirm = true;
            break;
            case "quest":
                DB_Quest.ForEachEntity(
                    entity => 
                    {
                        QuestDC temp = new QuestDC();
                        temp.no = entity.no;
                        temp.reward = 0;
                        temp.count = 0;
                        
                        this.quest.Add(temp);

                    }
                );
                confirm = true;
            break;
            case "skin":
                DB_Skin.ForEachEntity(
                    entity => 
                    {
                        SkinDC temp = new SkinDC();
                        temp.no = entity.no;
                        temp.level = 0;
                        temp.count = 0;
                        temp.stat = new List<StatPair>();
                        for(int i=0;i<entity.grade;i++)
                            temp.stat.Add(new StatPair());
                        
                        this.skin.Add(temp);

                            
                        //     //entity.Set<int>("idle1",entity.no);
                    }
                );
                confirm = true;
            break;
            case "collection":
                DB_Collection.ForEachEntity(
                    entity => 
                    {
                        CollectionDC temp = new CollectionDC();
                        temp.no = entity.no;
                        
                        this.collection.Add(temp);

                    }
                );
                confirm = true;
            break;
            case "passive":
                DB_Passive.ForEachEntity(
                    entity => 
                    {
                        if(entity.open){
                            PassiveDC temp = new PassiveDC();
                            temp.no = entity.no;
                            temp.level=0;
                            this.passive.Add(temp);
                        }
                    }
                );
                confirm = true;
            break;
            case "sticker":
                
                confirm = true;


            break;
            case "idle1Image":

                confirm = true;


            break;
            case "shop":
                this.shop.Add("createdTime",this.Timestamp());
                this.SaveDicAdd("shop");
                confirm = true;
            break;
            case "pass":
                DB_Pass.ForEachEntity(
                    entity => 
                    {
                        this.pass.Add(entity.name,new PassDC());
                        this.pass[entity.name].type = entity.type;
                        this.pass[entity.name].min = entity.min;
                        this.pass[entity.name].term = entity.term;
                        this.pass[entity.name].count = entity.count;
                        this.pass[entity.name].prog = 0;
                        this.pass[entity.name].wealth = entity.wealth;
                        this.pass[entity.name].check = new int[entity.count];
                    }
                );
                //출석체크 추가하기
                this.pass.Add("attendance",new PassDC());
                this.pass["attendance"].check = new int[28];

                //신규 계정 출석체크 추가하기
                this.pass.Add("newAttendance",new PassDC());
                this.pass["newAttendance"].check = new int[7];

                if(this.inEditor)
                    this.pass.SyncInspectorFromDictionary();
                
                this.SaveDicAdd("pass");
                confirm = true;
            break;
            default:
                confirm = true;
            break;
        }
        dataLoader.SetProgress(rate);
        return confirm;
    }

    public int GetAdBuffRemain(int no){
        if(this.wealth.adoff>=1) return UNLIMITED_VALUE;//무제한
        int remain = 0;
        switch(no){
            case 1:
                remain = this.wealth.adBuffRemain1;
            break;
            case 2:
                remain = this.wealth.adBuffRemain2;
            break;
            case 3:
                remain = this.wealth.adBuffRemain3;
            break;
            case 4:
                remain = this.wealth.adBuffRemain4;
            break;
        }
        return remain;
    }

    public void SetGender(int value){
        Global.player.Gender = value;
        Global.player.RefEquip();
    }

    public int Gender(){
        return Global.player.Gender;
    }

    public int PlayerSP(){
        int sp = 0;
        int passiveLevel = 0;
        foreach(PassiveDC passive in Global.data.passive){
            passiveLevel += (passive.level*(DB_Passive.Entity(passive.no).y+1));
        }
        sp = Global.data.level - passiveLevel;
        this.PlayerSetWealth(74,sp);
        return sp;
    }
    public int GetDailyByTimetamp(int timestamp){
        System.DateTime date = new System.DateTime(1970, 1, 1, 0, 0, 0, 0).ToLocalTime();
        date = date.AddSeconds(timestamp);
        return int.Parse(date.ToString("yyyyMMdd"));
    }
    public int GetDailyOnCreateTime(){
        return this.GetDailyByTimetamp(this.shop["createdTime"]);
    }
    public int Daily(){
        return int.Parse(this.ServerNow().ToString("yyyyMMdd"));
    } 
    public int GetDayOfWeek(){
        return (int)this.ServerNow().DayOfWeek;
    }
    public int GetHour(){
        return this.ServerNow().Hour;
    }
    public int GetMin(){
        return this.ServerNow().Minute;
    }
    public int GetSec(){
        return this.ServerNow().Second;
    }
    public DateTime ServerNow(){
        DateTime date = this.now;
        date = date.AddSeconds(Time.time - this.serverSyncTime);
        return date.ToLocalTime();
    }
    public bool IsHotTime(){
        int hour = this.GetHour();
        if(hour>=12 && hour<14) return true;
        if(hour>=18 && hour<20) return true;
        return false;
    }
    public int Timestamp(){
        return (int)((DateTimeOffset)this.ServerNow()).ToUnixTimeSeconds();
    }
    public int LocalTimeStamp(){
        var now = DateTime.Now.ToLocalTime();
        var span = (now - new DateTime(1970, 1, 1, 0, 0, 0, 0).ToLocalTime());
        int timestamp = (int)span.TotalSeconds;
        timestamp += this.serverTimeDiff;
        return timestamp;
    }

    void Update(){
        if(!this.loaded){
            
            if(this.LoadDatabase(this.loadList[this.loadCnt])){
                this.loadCnt++;
                this.loadProg = 0;
                if(this.loadCnt>=this.loadList.Length){
                    this.Data_Load();
                }
            }
            
            
        }
        else{
            
            if(this.serverTime!=0f){
                if(Time.time-this.serverTime>=SECONDS_PER_HOUR){//한시간에 한번씩
                    this.GetServerTime();
                    this.CheckMail();
                    //픽업 리스트 받아오기
                    //레이드 데이터 받아오기
                    this.GetTitleData();
                }
            }
            if(Global.player==null){
                if(GameObject.Find("Player")!=null){
                    Global.player = GameObject.Find("Player").GetComponent<Player>();
                    LinkPlayer();
                }
            }
            if(dataLoaded){
                int now = this.Timestamp();
                int today = this.Daily();       //daily계산인데 일단 wealth에 의존하는 걸로
                //pvp조작
                int thisweek = (Calc.GetDays(today)-4)/7;
                if(this.option.pvpweek != thisweek){
                    
                    int diff = (PVP_BASE_SCORE - this.wealth.pvp_score)/2;
                    
                    this.PlayerSetWealth(85,PVP_BASE_SCORE + diff);
                    this.option.pvpweek = thisweek;
                    
                    SaveDicAdd("option");
                    SaveDicAdd("wealth",true);
                    
                }
                if(wealth.daily < today){
                    if(wealth.free_ticket_search < 2)
                        this.PlayerSetWealth(19,2);
                    if(wealth.free_ticket_defence < 2)
                        this.PlayerSetWealth(20,2);
                    if(wealth.free_ticket_mine < 2)
                        this.PlayerSetWealth(21,2);
                    if(wealth.free_ticket_raid < 2)
                        this.PlayerSetWealth(22,2);
                    if(wealth.free_ticket_pvp < 2)
                        this.PlayerSetWealth(84,2);


                    int days = Calc.GetDays(today) - Calc.GetDays(wealth.daily);

                    if(this.pass["attendance"].prog>=this.pass["attendance"].check.Length){
                        bool confirm = true;
                        foreach(int check in this.pass["attendance"].check){
                            if(check<2){
                                confirm = false;
                                break;
                            }
                        }

                        if(confirm)//초기화
                        {
                            for(int i=0 ;i<this.pass["attendance"].check.Length;i++){
                                this.pass["attendance"].check[i] = 0;
                            }
                            this.pass["attendance"].prog = 0;
                        }
                    }


                    if(wealth.daily==0){
                        this.pass["attendance"].prog = 1;
                        this.pass["newAttendance"].prog = 1;
                    }
                    else
                    {
                        this.pass["attendance"].prog += 1;
                        this.pass["newAttendance"].prog += 1;
                        
                        Global.controller.newAttendancePopupOn();
                    }

                    if(this.pass["attendance"].prog>20000){
                        this.pass["attendance"].prog = 1;
                    }

                    
                    this.PlayerSetWealth(67,today);
                    this.DailyQuestReset();

                    SaveDicAdd("quest");
                    SaveDicAdd("pass");
                    SaveDicAdd("wealth",true);
                }

                
                foreach(KeyValuePair<string, int> pair in this.shopRefTimes){
                    int diff = pair.Value;
                    int reftime = Calc.GetDays(today);
                    if(this.shop[pair.Key] + diff <= reftime){
                        foreach(KeyValuePair<string,CatalogItem> pair2 in this.Catalog){
                            if(int.Parse(pair2.Value.Tags[2]) == pair.Value){
                                this.shop[pair2.Key] = 0;
                            }
                        }
                        int over = reftime - (this.shop[pair.Key] + diff);
                        
                        over = over % diff;
                        this.shop[pair.Key] = reftime - over;

                        
                        SaveDicAdd("shop",true);
                        if(this.inEditor)
                            this.shop.SyncInspectorFromDictionary();
                    }
                    
                }


                //초당 1회
                if(this.secTick==0) {//최초 1회
                    this.CalcAddedStat();
                    this.secTick = now;
                    //오프라인 보상 관련 코드
                    GameObject p = Instantiate(Global.controller.prefabList["OfflinePopup"], new Vector3(0f,0f,0f), Quaternion.identity,Global.controller.transform);
                    p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                    OfflinePopup popup = p.GetComponent<OfflinePopup>();

                    if(this.pass["newAttendance"].prog<=0){//특별출첵은 0이 될 수 없어
                        this.pass["newAttendance"].prog = 1;
                    }
                    Global.controller.newAttendancePopupOn();
                    
                    
                }
                int sec = now-this.secTick;
                if(sec>0){
                    for(int i=0;i<sec;i++){
                        for(int x=0;x<4;x++){
                            if(this.GetAdBuffRemain(x+1)>0)
                            {
                                switch(x+1){
                                    case 1:
                                        this.PlayerGetWealth(41,1);
                                        if(this.wealth.adBuffRemain1>0)
                                            this.PlayerGetWealth(37,-1);
                                    break;
                                    case 2:
                                        this.PlayerGetWealth(42,1);
                                        if(this.wealth.adBuffRemain2>0)
                                            this.PlayerGetWealth(38,-1);
                                    break;
                                    case 3:
                                        this.PlayerGetWealth(43,1);
                                        if(this.wealth.adBuffRemain3>0)
                                            this.PlayerGetWealth(39,-1);
                                    break;
                                    case 4:
                                        this.PlayerGetWealth(44,1);
                                        if(this.wealth.adBuffRemain4>0)
                                            this.PlayerGetWealth(40,-1);
                                    break;
                                }
                            }
                        }
                    }
                    this.secTick = now;
                }
                

                //패스 관리
                bool refPass = false;
                bool passBulbOn = Global.controller.GetBulb("Pass");
                foreach(KeyValuePair<string,PassDC> pair in this.pass){
                    switch(pair.Value.type){
                        case 1:
                            if(this.level != pair.Value.prog){
                                pair.Value.prog = this.level;
                                refPass = true;
                            }
                        break;
                        case 2:
                            if(this.wealth.progress != pair.Value.prog){
                                pair.Value.prog = this.wealth.progress;
                                refPass = true;
                            }
                        break;
                        case 3:
                            if(this.wealth.active_upgrade != pair.Value.prog){
                                pair.Value.prog = this.wealth.active_upgrade;
                                refPass = true;
                            }
                        break;
                    }
                }
                if(this.inEditor){
                    if(refPass) this.pass.SyncInspectorFromDictionary();
                }

                if(refPass){
                    passBulbOn = false;
                    foreach(KeyValuePair<string,PassDC> pair in this.pass){
                        if(!passBulbOn){
                            if(pair.Value.type!=0){
                                int index = (pair.Value.prog-pair.Value.min)/pair.Value.term;
                                index -= 1;
                                if(index>pair.Value.check.Length) index = pair.Value.check.Length;
                                if(index>0){
                                    bool buy = false;
                                    if(Global.data.wealth[pair.Value.wealth] != 0)
                                        buy = true;
                                    
                                    for(int i=0;i<index;i++){
                                        if(pair.Value.check[i]%10 == 0){
                                            passBulbOn = true;
                                            break;
                                        }
                                        else if(pair.Value.check[i]/10 == 0 && buy){
                                            passBulbOn = true;
                                            break;
                                        }
                                    }
                                }

                            }
                        }
                    }
                }

                Global.controller.SetBulb("Pass",passBulbOn);
                
                    
                SetData();
            }
        }

        
    }


    void LinkPlayer(){
        if(Global.player!=null){
            Player player = Global.player;
            player.stat = this.stat;
            player.equip = this.equip; //데이터와 링크
            player.equipSkin = this.equipSkin;
            player.active = this.active;
            player.RefEquip();

            
        }

    }
    public void PlayerSetWealth(int value=1,long count=0,bool log = true){
        string crypto = Calc.SHA256Base64(wealth[value-1].ToString());
        if(crypto == wealthCrypto[value-1]){
            if(log){
                FirebaseAnalytics.LogEvent("Wealth",
                    new Firebase.Analytics.Parameter("ID", this.playfabCharId),
                    new Firebase.Analytics.Parameter("WealthNo", value),
                    new Firebase.Analytics.Parameter("Count", count),
                    new Firebase.Analytics.Parameter("Change", count - wealth[value-1]));
            }
            wealth[value-1] = count;
            wealthCrypto[value-1] = Calc.SHA256Base64(wealth[value-1].ToString());
            if(value==2) {
                float now = Time.time;
                if(now - this.diaReportTime > 1f)
                {
                    this.Report("Dia",(int)count);
                    this.diaReportTime = now;
                }
            }
            
        }
        else{
            this.Report("Cheat");
            this.canSave = false;
            Global.controller.NoticeAndExit("banned");
        }
    }
    public void PlayerSetWealth(int value=1,int count=0,bool log = true){
        string crypto = Calc.SHA256Base64(wealth[value-1].ToString());
        if(crypto == wealthCrypto[value-1]){
            wealth[value-1] = count;
            wealthCrypto[value-1] = Calc.SHA256Base64(wealth[value-1].ToString());
            if(value==2) this.Report("Dia",count);
        }
        else{
            this.Report("Cheat");
            this.canSave = false;
            Global.controller.NoticeAndExit("banned");
        }
    }
    public void PlayerGetWealth(int value=1,int count=0,bool log = true){
        PlayerSetWealth(value,(int)wealth[value-1]+count,log);
    }
    public void PlayerGetWealth(int value=1,long count=0,bool log = true){
        PlayerSetWealth(value,(long)wealth[value-1]+count,log);
    }
    public void PlayerGetProduct(string itemId,int count=1){
        List<CustomProduct> products = JsonUtility.FromJson<Serialization<CustomProduct>>(Global.data.GetCatalog()[itemId].CustomData).ToList();

        
        List<Stuff> rewardList = new List<Stuff>();
        foreach(CustomProduct product in products){
            Stuff stuff = new Stuff();

            stuff.type = product.type;
            stuff.value = product.value;
            stuff.count = product.count * count;

            rewardList.Add(stuff);
        }

        Global.data.PlayerGetStuffs(rewardList);

        GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
        popup.GetComponent<LightRewardPopup>().Rewards = rewardList;
    }
    
    public void PlayerGetItem(int itemNo){
        PlayerGetItem(itemNo,1);
    }
    public void PlayerGetItem(int itemNo,int count){
        if(item[itemNo].count==0){
            item[itemNo].s=1;
            Global.controller.SetBulb("Inventory",true);
        }
        item[itemNo].count += count;
        SaveDicAdd("item",true);
    }
    public void PlayerGetActive(int activeNo){
        PlayerGetActive(activeNo,1);
    }
    public void PlayerGetActive(int activeNo,int count){
        if(active[activeNo].count==0){
            active[activeNo].s=1;
            Global.controller.SetBulb("Skill",true);
        }
        active[activeNo].count += count;
        SaveDicAdd("active",true);
    }
    public void PlayerGetExp(long exp,bool save=true,bool imp=false,bool log = true){  //경험치 획득은 이쪽으로
        this.PlayerGetWealth(3,exp,log);
        if(save) SaveDicAdd("wealth",imp);
        
        long nexp = Calc.exp(this.stat); 
        long rexp = Global.info.GetExp(level+1) - nexp;
        if(wealth.exp>=rexp)
            Global.controller.SetBulb("Status",true);
        else
            Global.controller.SetBulb("Status",false);
    }
    public void PlayerGetSkin(int skinNo){
        PlayerGetSkin(skinNo,1);
    }
    public void PlayerGetSkin(int skinNo, int count){
        if(skin[skinNo].count==0){
            skin[skinNo].s=1;
            Global.controller.SetBulb("Skin",true);
        }
        skin[skinNo].count += count;
        SaveDicAdd("skin",true);
    }
    public void CollectionCheck(){
        DB_Collection.ForEachEntity(
            entity => 
            {
                if(entity.open){
                    bool confirm = true;
                    if(entity.collection1 != -1){
                        if(Global.data.item[entity.collection1].count-1 < entity.collection1Count) confirm = false;
                    }
                    if(entity.collection2 != -1){
                        if(Global.data.item[entity.collection2].count-1 < entity.collection2Count) confirm = false;
                    }
                    if(entity.collection3 != -1){
                        if(Global.data.item[entity.collection3].count-1 < entity.collection3Count) confirm = false;
                    }
                    if(entity.collection4 != -1){
                        if(Global.data.item[entity.collection4].count-1 < entity.collection4Count) confirm = false;
                    }

                    if(confirm){
                        Global.controller.SetBulb("Collection",true);
                        return;
                    }
                }
                
            }
        );
    }
    public void PlayerGetStuffs(Stuff[] list){
        PlayerGetStuffs(new List<Stuff>(list));
    }
    public void PlayerGetStuffs(List<Stuff> list){
        bool getItem = false;
        foreach(var stuff in list){
            if(stuff.type=="item"){
                PlayerGetItem(stuff.value,(int)stuff.count);
                getItem = true;
            }
            else if(stuff.type=="active"){
                PlayerGetActive(stuff.value,(int)stuff.count);
            }
            else if(stuff.type=="wealth"){
                PlayerGetWealth(stuff.value,stuff.count);
                SaveDicAdd("wealth",true);
                
            }
            else if(stuff.type=="skin"){
                PlayerGetSkin(stuff.value,(int)stuff.count);
            }
            
        }
        if(getItem){
            Global.controller.RefreshRecommendEquip();
        }
    }
    public void CheckMail(){
        PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest()
        , result =>
        {
            if(result.Inventory.Count>0){
                Global.controller.SetBulb("Mail",true);
            }
            
        }, error=>{
    
        });
    }
    public void GetServerTime()
    {
        this.serverTime = Time.time;
        PlayFabClientAPI.GetTime(new GetTimeRequest(),
            result =>
            {//한국은 +9시간이니까 
                this.now = result.Time;
                this.serverSyncTime = Time.time;

                this.serverTimeDiff = this.Timestamp() - this.LocalTimeStamp();//9시간 조정은 제외하고

            }, DisplayPlayfabError);
    }

    private void DisplayPlayfabError(PlayFabError error)
    {
    }
    
    public void SetTempNickName(){
        this.nickname = "NEWBIE#"+UnityEngine.Random.Range(NICKNAME_MIN_RANGE,NICKNAME_MAX_RANGE);
        PlayFabClientAPI.UpdateUserTitleDisplayName(new UpdateUserTitleDisplayNameRequest {
        DisplayName = this.nickname
        }, result=> SetTempNickNameOnUpdated(result), SetTempNickNameFailureCallback);
    }
    private void SetTempNickNameOnUpdated(UpdateUserTitleDisplayNameResult updateResult) {
        this.nickname = updateResult.DisplayName;
        Global.controller.PlayerName.Refresh(true);
    }
    private void SetTempNickNameFailureCallback(PlayFabError error){
        Calc.Log("errorCode : "+error.ErrorMessage);
        this.SetTempNickName();
    }

    public void SetNickName(string nickname){
        PlayFabClientAPI.UpdateUserTitleDisplayName(new UpdateUserTitleDisplayNameRequest {
        DisplayName = nickname
        }, result=> SetNickNameOnUpdated(result), SetNickNameFailureCallback);
    }
    private void SetNickNameOnUpdated(UpdateUserTitleDisplayNameResult updateResult) {
        this.PlayerGetWealth(36,-1);
        this.nickname = updateResult.DisplayName;
        Global.controller.PlayerName.Refresh(true);
        this.SaveDicAdd("wealth",true);
    }
    private void SetNickNameFailureCallback(PlayFabError error){
        Calc.Log("errorCode : "+error.ErrorMessage);
        Global.controller.ShowNicknameInput(error.ErrorMessage);
    }

    public void SetAvatar(){
        PlayFabClientAPI.UpdateAvatarUrl(new UpdateAvatarUrlRequest {
        ImageUrl = JsonUtility.ToJson(equip)+"_"+JsonUtility.ToJson(equipSkin)}, result=> SetAvatarOnUpdated(result), SetAvatarFailureCallback);
    }
    private void SetAvatarOnUpdated(EmptyResponse updateResult) {
    }
    private void SetAvatarFailureCallback(PlayFabError error){
    }

    public void SetLevel(int level){
        PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
        Statistics = new List<StatisticUpdate> {
                new StatisticUpdate {
                    StatisticName = "Level",
                    Value = level
                }
            }
        }, result=> SetLevelOnStatisticsUpdated(result), SetLevelFailureCallback);
    }

    private void SetLevelOnStatisticsUpdated(UpdatePlayerStatisticsResult updateResult) {
    }

    private void SetLevelFailureCallback(PlayFabError error){
    }

    public void UpdatePvpScore(bool forced = false){
        if(this.level<100) return;
        int dayofweek = this.GetDayOfWeek();
        int nowhour = this.GetHour();
        if(dayofweek == 1 && nowhour >= 0 && nowhour < 12){
            if(forced){
                PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
                Statistics = new List<StatisticUpdate> {
                        new StatisticUpdate {
                            StatisticName = "PVP",
                            Value = this.wealth.pvp_score
                        }
                    }
                }, result=> SetProgressOnStatisticsUpdated(result), SetProgressFailureCallback);
            }
        }
        else{
            PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
            Statistics = new List<StatisticUpdate> {
                    new StatisticUpdate {
                        StatisticName = "PVP",
                        Value = this.wealth.pvp_score
                    }
                }
            }, result=> SetProgressOnStatisticsUpdated(result), SetProgressFailureCallback);
        }
        
    }

    public void Report(string type,int value = 1){
        #if UNITY_EDITOR
        #else
        PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
        Statistics = new List<StatisticUpdate> {
                new StatisticUpdate {
                    StatisticName = type,
                    Value = value
                }
            }
        }, result=> SetProgressOnStatisticsUpdated(result), SetProgressFailureCallback);
        #endif
        
    }
    //         try
        
    public void SetScore(string type,int value = 1,saveFunc callback = null){
        if(value < 1) value = 1;    //최소점수
        PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
        Statistics = new List<StatisticUpdate> {
                new StatisticUpdate {
                    StatisticName = type,
                    Value = value
                }
            }
        }, result=> {
            if(callback!=null) callback();
        }, SetProgressFailureCallback);
        
    }

    public void SetProgress(int progress){
        PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest {
        Statistics = new List<StatisticUpdate> {
                new StatisticUpdate {
                    StatisticName = "Progress",
                    Value = progress
                }
            }
        }, result=> SetProgressOnStatisticsUpdated(result), SetProgressFailureCallback);
        FirebaseAnalytics.LogEvent("Progress",
            new Firebase.Analytics.Parameter("ID", this.playfabCharId),
            new Firebase.Analytics.Parameter("MapNo", progress));
        this.PlayerSetWealth(76,progress);
        this.SaveDicAdd("wealth",true);
    }

    private void SetProgressOnStatisticsUpdated(UpdatePlayerStatisticsResult updateResult) {
    }

    private void SetProgressFailureCallback(PlayFabError error){
    }


    public Dictionary<string, string> GetDataDictionary(){
        Dictionary<string, string> data = new Dictionary<string, string>();
        int cnt = 0;
        string debugText = "";
        for(int i=0;i<this.dicList.Length;i++){
            string key = this.dicList[i];
            if(this.saveDic.ContainsKey(key)&&cnt<10){
                var value = this.GetType().GetField(key).GetValue(this);
                var type = value.GetType();
                switch(key){
                    case "item":
                        data.Add(key,JsonUtility.ToJson(new Serialization<Item>(item)));
                        CollectionCheck();
                        break;
                    case "map":
                        data.Add(key,JsonUtility.ToJson(new Serialization<Map>(map)));
                        break;
                    case "active":
                        data.Add(key,JsonUtility.ToJson(new Serialization<ActiveDC>(active)));
                        break;
                    case "passive":
                        data.Add(key,JsonUtility.ToJson(new Serialization<PassiveDC>(passive)));
                        break;
                    case "quickslot":
                        data.Add(key,JsonUtility.ToJson(new Serialization<QuickSlotDC>(quickslot)));
                        break;
                    case "pet":
                        data.Add(key,JsonUtility.ToJson(new Serialization<PetDC>(pet)));
                        break;
                    case "skin":
                        data.Add(key,JsonUtility.ToJson(new Serialization<SkinDC>(skin)));
                        break;
                    case "quest":
                        data.Add(key,JsonUtility.ToJson(new Serialization<QuestDC>(quest)));
                        break;
                    case "equip":
                        SetAvatar();
                        data.Add(key,JsonUtility.ToJson(value));
                        break;
                    case "equipSkin":
                        SetAvatar();
                        data.Add(key,JsonUtility.ToJson(value));
                        break;
                    case "collection":
                        data.Add(key,JsonUtility.ToJson(new Serialization<CollectionDC>(collection)));
                        break;
                    case "shop":
                        data.Add(key,JsonConvert.SerializeObject(this.shop));
                        break;
                    case "pass":
                        data.Add(key,JsonConvert.SerializeObject(this.pass));
                        break;
                    default:
                        data.Add(key,JsonUtility.ToJson(value));
                        break;
                }
                
                this.saveDic.Remove(key);
                cnt++;
                debugText += " "+key;
            }
        }
              
        return data;
    }
    public void SetId(string charId){
        this.playfabCharId = charId;

        //로그인 완료 후
        RefreshIAPItems();

        
        this.GetServerTime();
        this.CheckMail();
    }

    public void SaveDicAdd(string name){
        SaveDicAdd(name,false);
    }
    public void SaveDicAdd(string name,bool imp){
        this.saveDic[name] = true;
        if(imp) saveTerm = 1;
    }
    public void SaveDicAddAll(){
        SaveDicAddAll(false,null);
    }
    public void SaveDicAddAll(bool imp,saveFunc callback = null){
        for(int i=0;i<dicList.Length;i++){
            SaveDicAdd(dicList[i],imp);
        }
        if(callback!=null) {
            this.saveCallback = callback;
            this.saveCnt = this.dicList.Length/10;
            this.fullSave = true;
        }
    }

    public void CalcAddedStat(){
        this.addedStat = new Stat();
        
        var eType = this.equip.GetType();
        var eFields = eType.GetFields();

        foreach(var e in eFields) {  //착용한 아이템들
            int itemNo = (int)e.GetValue(this.equip);
            if(itemNo != -1) {
                var item = DB_Item.Entity(itemNo);
                var upgrade = this.item[itemNo].upgrade;
                Stat lStat = Calc.ConvertInfo(item.lStat);
                Stat stat = Calc.ConvertInfo(item.stat);
                lStat = Calc.MulStat(lStat,upgrade);
                this.addedStat = Calc.SumStat(this.addedStat,lStat);
                this.addedStat = Calc.SumStat(this.addedStat,stat);
            }
        }

        foreach(var p in this.pet) {    //펫 보유 효과 및 장착 효과
            if(p.purchase){
                var dbpet = DB_Pet.Entity(p.no);
                Stat stat = Calc.ConvertInfo(dbpet.hStat as StatInfo);
                
                if(p.equip){
                    Stat eStat = Calc.StatPairListToStat(p.stat);
                    stat = Calc.SumStat(stat,eStat);
                }
                this.addedStat = Calc.SumStat(this.addedStat,stat);
            }
        }

        //여기서 스킨 장착효과 적용.
        var seType = this.equipSkin.GetType();
        var seFields = seType.GetFields();

        foreach(var se in seFields){
            int skinNo = (int)se.GetValue(this.equipSkin);
            if(skinNo != -1) {
                var skin = this.skin[skinNo];
                this.addedStat = Calc.SumStat(this.addedStat,Calc.StatPairListToStat(skin.stat));
            }
        }

        //여기서 패시브 적용
        foreach(var p in this.passive) {
            if(p.level>0){
                var dbpassive = DB_Passive.Entity(p.no);
                Stat stat = Calc.ConvertInfo(dbpassive.value as StatInfo);
                stat = Calc.MulStat(stat,p.level);
                this.addedStat = Calc.SumStat(this.addedStat,stat);
            }
        }

        //여기서 광고버프 적용
        for(int x=0;x<4;x++){
            if(this.GetAdBuffRemain(x+1)>0)
            {
                switch(x+1){
                    case 1:
                        this.addedStat.attInc += Global.info.AdBuffRate(this.wealth.adBuffLevel1);
                    break;
                    case 2:
                        this.addedStat.satInc += Global.info.AdBuffRate(this.wealth.adBuffLevel2);
                    break;
                    case 3:
                        this.addedStat.goldInc += Global.info.AdBuffRate(this.wealth.adBuffLevel3);
                    break;
                    case 4:
                        this.addedStat.expInc += Global.info.AdBuffRate(this.wealth.adBuffLevel4);
                    break;
                }
            }
        }


        int level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.all_upgrade));
        this.addedStat.expInc += (level-1)*0.01f;
        level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.weapon_upgrade));
        this.addedStat.attInc += (level-1)*0.01f;
        level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.hat_upgrade));
        this.addedStat.satInc += (level-1)*0.01f;
        level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.top_upgrade));
        this.addedStat.defInc += (level-1)*0.01f;
        level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.bottom_upgrade));
        this.addedStat.mhpInc += (level-1)*0.01f;
        level = Calc.GetUpgradeLevel(Mathf.RoundToInt(wealth.shoes_upgrade));
        this.addedStat.catInc += (level-1)*0.01f;


        SaveDicAdd("addedStat");

        
        this.RefreshCombat(true);
    }
    public void VersionCheck(){
        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest()
        {
            Keys = { "version" }
        }, result =>
        {
            
            
        }, error=>{
    
        });
    }
    public void SetData(){  
        float now = Time.time;
        if(now - saveTime > saveTerm){
            if(playfabCharId!=null){
                if(this.canSave){
                    if(this.saveDic.Count>0)
                    {
                        Dictionary<string, string> data = GetDataDictionary();
                        var request = new UpdateUserDataRequest {Data = data,Permission = UserDataPermission.Public};
                        PlayFabClientAPI.UpdateUserData(request, SetDataOnLoginSuccess, SetDataOnLoginFailure);
                        saveTime = now;
                        if(this.saveDic.Count>0) saveTerm = 1;
                        else saveTerm = 10;
                    }
                }
                
            }
            
        }
    }
    private void SetDataOnLoginSuccess(UpdateUserDataResult result)
    {
        this.CLcount = 0;//접속끊김 카운트 초기화
        if(this.fullSave){
            if(this.saveCnt<=0){
                this.fullSave = false;
                this.saveCallback();
                this.saveCallback = null;
            }
            this.saveCnt--;
        }
    }

    private void SetDataOnLoginFailure(PlayFabError error)
    {
        
        if(error.Error == PlayFabErrorCode.DataUpdateRateExceeded || error.Error == PlayFabErrorCode.ConcurrentEditError || error.Error == PlayFabErrorCode.APIClientRequestRateLimitExceeded || error.Error == PlayFabErrorCode.APIConcurrentRequestLimitExceeded )
        {
            this.SaveDicAddAll();
        }
        else if(error.Error == PlayFabErrorCode.AccountBanned){
            Global.controller.NoticeAndExit("banned");
        }
        else{
            if(this.CLcount>=10){
                Global.controller.NoticeAndExit("connection_lost");
            }
            else{
                this.CLcount++;
            }
        }
    }
    
    void ChatServerConnect(){
        // // Set your favourite region. "EU", "US", and "ASIA" are currently supported.
        chat.Connect(this.playfabCharId);
    }

    public void GetProgressAroundLeaderboad(){
        GetProgressAroundLeaderboad(null);
    }
    public void GetProgressAroundLeaderboad(func call,int count = 10){
        PlayFabClientAPI.GetLeaderboardAroundPlayer(new GetLeaderboardAroundPlayerRequest()
        {
            StatisticName = "Progress",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            if(call!=null) call(result.Leaderboard);
        }, error=>{

    
        });
    }

    public void GetProgressLeaderboard(){
        GetProgressLeaderboard(null);
    }
    public void GetProgressLeaderboard(func call,int count = 10)
    {

        PlayFabClientAPI.GetLeaderboard(new GetLeaderboardRequest()
        {
            StatisticName = "Progress",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            

            if(call!=null) call(result.Leaderboard);
        }, error=>{
    
        });


    }

    public void GetRaidAroundLeaderboad(func call,int count = 10){
        PlayFabClientAPI.GetLeaderboardAroundPlayer(new GetLeaderboardAroundPlayerRequest()
        {
            StatisticName = "RaidScore",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            if(call!=null) call(result.Leaderboard);
        }, error=>{

    
        });
    }

    public void GetRaidLeaderboard(func call,int count = 10)
    {

        PlayFabClientAPI.GetLeaderboard(new GetLeaderboardRequest()
        {
            StatisticName = "RaidScore",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            

            if(call!=null) call(result.Leaderboard);
        }, error=>{
    
        });


    }

    public void GetPvpAroundLeaderboad(func call,int count = 10){
        PlayFabClientAPI.GetLeaderboardAroundPlayer(new GetLeaderboardAroundPlayerRequest()
        {
            StatisticName = "PVP",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            if(call!=null) call(result.Leaderboard);
        }, error=>{

    
        });
    }

    public void GetPvpLeaderboard(func call,int count = 10)
    {

        PlayFabClientAPI.GetLeaderboard(new GetLeaderboardRequest()
        {
            StatisticName = "PVP",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            

            if(call!=null) call(result.Leaderboard);
        }, error=>{
    
        });


    }


    public void GetLevelAroundLeaderboad(func call,int count = 10){
        PlayFabClientAPI.GetLeaderboardAroundPlayer(new GetLeaderboardAroundPlayerRequest()
        {
            StatisticName = "Level",
            MaxResultsCount = count,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true,
                ShowStatistics = true
            }
        }, result =>
        {
            if(call!=null) call(result.Leaderboard);
        }, error=>{

    
        });
    }

    public void GetUserData(string enemyId,List<string> keys,UserDataCallback call){
        var request = new GetUserDataRequest { 
            PlayFabId = enemyId,
            Keys = keys
        };
        PlayFabClientAPI.GetUserData(request, (result) => {
            if(call!=null) call(result);
        }, GetDataOnLoginFailure);
    }

    public void GetData(){
        var request = new GetUserDataRequest { PlayFabId = this.playfabCharId};
        PlayFabClientAPI.GetUserData(request, GetDataOnLoginSuccess, GetDataOnLoginFailure);

        
    }

    private void GetDataOnLoginSuccess(GetUserDataResult result)
    {
        WriteData(result.Data);
    }

    private void GetDataOnLoginFailure(PlayFabError error)
    {
    }

    private void WriteData(Dictionary<string, PlayFab.ClientModels.UserDataRecord> data){

        Dictionary<string,string> buildinfo = new Dictionary<string, string>();
        
        foreach(var key in data.Keys){
            switch(key){
                case "wealth": 
                    this.wealth = JsonUtility.FromJson<Wealth>(data[key].Value);
                    this.wealthCrypto.SetCrypto(this.wealth);
                break;
                case "stat":
                    this.stat = JsonUtility.FromJson<Stat>(data[key].Value);
                break;
                case "addedStat":
                    this.addedStat = JsonUtility.FromJson<Stat>(data[key].Value);
                break;
                // case "player":
                case "equip":
                    this.equip = JsonUtility.FromJson<Equip>(data[key].Value);
                    if(this.equip.hair == 0) this.equip.hair = -1;
                    if(this.equip.face == 0) this.equip.face = -1;
                break;
                case "equipSkin":
                    this.equipSkin = JsonUtility.FromJson<Equip>(data[key].Value);
                    if(this.equipSkin.hair == 0 || this.equipSkin.hair == -1) this.equipSkin.hair = 236;
                    if(this.equipSkin.face == 0) this.equipSkin.face = -1;
                break;
                case "item":
                    List<Item> itemdc = JsonUtility.FromJson<Serialization<Item>>(data[key].Value).ToList();

                    for(int i=0;i<this.item.Count;i++){
                        if(itemdc.Count > i){  
                            this.item[i] = itemdc[i];
                        }
                    }
                    
                break;
                case "map":
                    
                    List<Map> mapdc = JsonUtility.FromJson<Serialization<Map>>(data[key].Value).ToList();
                    for(int i=0;i<this.map.Count;i++){
                        if(mapdc.Count > i){  
                            this.map[i] = mapdc[i];
                        }
                    }
                    if(this.map.Count>mapdc.Count){//새로생긴 맵이 있을 때
                        if(this.map[mapdc.Count-1].clear){
                            this.map[mapdc.Count].open = true;
                        }
                    }
                break;
                case "active":
                    
                    List<ActiveDC> activedc = JsonUtility.FromJson<Serialization<ActiveDC>>(data[key].Value).ToList();
                    for(int i=0;i<this.active.Count;i++){
                        if(activedc.Count > i){  
                            this.active[i] = activedc[i];
                        }
                        this.active[i].usedTime=0;
                        this.active[i].remainCoolTime=0;
                    }
                break;
                case "passive":
                    List<PassiveDC> passivedc = JsonUtility.FromJson<Serialization<PassiveDC>>(data[key].Value).ToList();
                    for(int i=0;i<this.passive.Count;i++){
                        if(passivedc.Count > i){  
                            this.passive[i] = passivedc[i];
                        }
                    }
                break;
                case "quickslot":
                    List<QuickSlotDC> quickslotdc = JsonUtility.FromJson<Serialization<QuickSlotDC>>(data[key].Value).ToList();
                    for(int i=0;i<this.quickslot.Count;i++){
                        if(quickslotdc.Count > i){  
                            this.quickslot[i] = quickslotdc[i];
                        }
                    }
                break;
                case "pet":

                    List<PetDC> petdc = JsonUtility.FromJson<Serialization<PetDC>>(data[key].Value).ToList();
                    for(int i=0;i<this.pet.Count;i++){
                        if(petdc.Count > i){  
                            this.pet[i] = petdc[i];
                        }
                    }
                    

                break;
                case "skin":

                    List<SkinDC> skindc = JsonUtility.FromJson<Serialization<SkinDC>>(data[key].Value).ToList();
                    for(int i=0;i<this.skin.Count;i++){
                        if(skindc.Count > i){  
                            this.skin[i] = skindc[i];
                        }
                    }
                    

                break;
                case "quest":
                    List<QuestDC> questdc = JsonUtility.FromJson<Serialization<QuestDC>>(data[key].Value).ToList();
                    //게임 데이터 길이가 달라졌을 경우를 위해
                    for(int i=0;i<this.quest.Count;i++){
                        if(questdc.Count > i){  
                            this.quest[i] = questdc[i];
                        }
                    }
                break;
                case "collection":
                    List<CollectionDC> collectiondc = JsonUtility.FromJson<Serialization<CollectionDC>>(data[key].Value).ToList();
                    //게임 데이터 길이가 달라졌을 경우를 위해
                    for(int i=0;i<this.collection.Count;i++){
                        if(collectiondc.Count > i){  
                            this.collection[i] = collectiondc[i];
                        }
                    }
                break;
                case "shop":
                    Dictionary<string,int> _shop = JsonConvert.DeserializeObject<Dictionary<string,int>>(data[key].Value);
                    foreach(var _key in _shop.Keys){
                        this.shop[_key] = _shop[_key];

                        
                    }

                    if(this.inEditor)
                        this.shop.SyncInspectorFromDictionary();
                break;
                case "pass":
                    Dictionary<string,PassDC> _pass = JsonConvert.DeserializeObject<Dictionary<string,PassDC>>(data[key].Value);
                    foreach(var _key in _pass.Keys){
                        this.pass[_key] = _pass[_key];
                    }
                    if(this.inEditor)
                        this.pass.SyncInspectorFromDictionary();
                break;
                case "option":
                    this.option = JsonUtility.FromJson<UserOption>(data[key].Value);
                break;
                case "buildinfo": //빌드 인포 검증
                    buildinfo = JsonConvert.DeserializeObject<Dictionary<string,string>>(data[key].Value);
                break;
                // case "nickname":
            }

            
        }

        //빌드 인포 기록
        if(buildinfo.ContainsKey("installName_"+Application.installerName))
            buildinfo["installName_"+Application.installerName] = "";
        else
            buildinfo.Add("installName_"+Application.installerName,"");
        if(buildinfo.ContainsKey("installMode_"+Application.installMode.ToString()))
            buildinfo["installMode_"+Application.installMode.ToString()] = "";
        else
            buildinfo.Add("installMode_"+Application.installMode.ToString(),"");
        if(buildinfo.ContainsKey("GUID"))
            buildinfo["GUID"] = Application.buildGUID;
        else
            buildinfo.Add("GUID",Application.buildGUID);
        if(buildinfo.ContainsKey("Genuine_"+Application.genuine.ToString()))
            buildinfo["Genuine_"+Application.genuine.ToString()] = "";
        else
            buildinfo.Add("Genuine_"+Application.genuine.ToString(), "");

        Dictionary<string, string> bInfo = new Dictionary<string, string>();
        bInfo.Add("buildinfo", JsonConvert.SerializeObject(buildinfo));

        var request = new UpdateUserDataRequest {Data = bInfo,Permission = UserDataPermission.Private};
        PlayFabClientAPI.UpdateUserData(request, (result)=>{

        }, (error)=>{

        });

        if(this.wealth.ver <= 1){
            this.shop["refTime1"] = 0;
            this.shop["refTime7"] = 0;
            this.shop["refTime30"] = 0;
            this.PlayerSetWealth(82,2);
        }
        if(this.wealth.ver <= 3){
            this.PlayerSetWealth(86,1);
            this.PlayerSetWealth(82,4);
        }
        
        //픽업 리스트 받아오기
        //레이드 데이터 받아오기
        this.GetTitleData();

        //데이터 로드 완료 시점
        Global.controller.gameObject.SetActive(true);//게임 UI 켜기
        Global.controller.LoadedData();
        dataLoaded = true;
        SceneManager.LoadScene("TownLoad");

        this.RefreshLevel(false);

        //이벤트 티켓 초기화
        if(this.wealth.e2 != 2){
            this.PlayerSetWealth(60,0);
            this.PlayerSetWealth(61,2);
            
            this.shop["event1_0007"] = 0;
            this.shop["event1_0008"] = 0;
        }

        if(this.wealth.pvp_score == 0){
            this.PlayerSetWealth(85,PVP_BASE_SCORE);
            this.UpdatePvpScore();
        }


        if(this.nickname == null || this.nickname == ""){
            Global.data.SetTempNickName();
        }

        if(this.item[4].count==0 && this.level == 1){
            Global.controller.ShowStylePopup();
        }
        if(this.wealth.cGen > 0){
            Global.controller.ShowGenderPopup();
        }

        LinkPlayer();
        //무기 체크를 위한 퀵슬롯 새로고침
        Global.controller.RefreshQuickslot();

        //채팅서버 접속
        ChatServerConnect();

        //전투력측정 최초
        this.RefreshCombat();

        FirebaseAnalytics.LogEvent("Login",
            new Firebase.Analytics.Parameter("ID", this.playfabCharId));

    }

    public void RefreshCombat(bool alert = false){
        Stat stat = Calc.SumStat(Global.player.stat,this.addedStat);
        long combat = Calc.CombatValue(stat);
        if(this.combatValue != combat){
            if(alert){
                Global.controller.ShowCombatAlert(this.combatValue,combat);
            }
            
            this.combatValue = combat;
        }

    }

    public void GiveAllItems(){
        for(int i=0;i<this.item.Count;i++){
            this.item[i].count +=1;
        }
        SaveDicAdd("item");
    }
    public void GiveAllActive(){
        for(int i=0;i<this.active.Count;i++){
            this.active[i].count +=1;
        }
        SaveDicAdd("active");
    }

    public void RefreshLevel(){
        RefreshLevel(true);
    }
    public void RefreshLevel(bool effect){
        long nexp = Calc.exp(this.stat); 
        this.level = Global.info.GetLevel(nexp);
        if(effect){
            if(this._level != this.level){
                var impact = Global.poolManager.GetObject("RevivalImpact").GetComponent<Projectile>();
                impact.Init();
                impact.transform.position = Global.player.transform.position;
                impact.deal.att = Global.player.rStat.att * 10;
                SetLevel(this.level);
                this.QuestCheckByNo(6);

                //벌브 체크
                long rexp = Global.info.GetExp(level+1) - nexp;
                if(wealth.exp>=rexp)
                    Global.controller.SetBulb("Status",true);
                else
                    Global.controller.SetBulb("Status",false);
            }
        }
        this._level = this.level;
        this.PlayerSP();
        Global.controller.RefreshQuickslot();
    }

    public void Tutorial(int type,int cnt=1){
        switch(wealth.tutorial){
            case 19:case 24:case 28:case 33:case 37:
            if(type==1)//몬스터 킬
                Global.data.PlayerGetWealth(69,cnt);
            break;
        }
    }

    public void QuestCheckByNo(int questNo){
        QuestCheckByNo(questNo,1);
    }
    public void QuestCheckByNo(int questNo,int value){//그러니까no는 절대 바뀌면 안돼
        if(this.quest[questNo].isComplete) return;
        this.quest[questNo].count += value;
        SaveDicAdd("quest");

        int count = Global.data.quest[questNo].count;
        int objCount = DB_Quest.Entity(questNo).objectCount;
        if(count/objCount >= 1)
            Global.controller.SetBulb("Quest",true);
    }
    public void DailyQuestReset(){
        DB_Quest.ForEachEntity(
            entity => 
            {
                if(entity.type=="daily"){
                    if(this.quest[entity.no].isComplete){
                        this.quest[entity.no].isComplete = false;
                        this.quest[entity.no].reward = 0;
                    }
                    else{
                        int count = this.quest[entity.no].count;
                        int objCount = entity.objectCount;
                        if(count > objCount) count = objCount;
                        int rCount = Mathf.FloorToInt(count/objCount);
                        int rwd = 0;

                        if(rCount>=1)
                        {
                            rwd = Mathf.FloorToInt(count/objCount);
                            rwd = rwd * entity.reward;
                        }
                        rwd += this.quest[entity.no].reward;

                        this.quest[entity.no].reward = rwd;
                    }
                    
                    this.quest[entity.no].count = 0;
                    
                }

            }
        );
    }

    public CatalogDic GetCatalog(){
        return Catalog;
    }
    private void GetTitleData(){
        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(){
            Keys = new List<string> {"pickuplist"}
        },
        result => {
            this.pickup = JsonConvert.DeserializeObject<PickupDC[]>(result.Data["pickuplist"]);
        },
        error => {
        });
    }
            

    private void RefreshIAPItems() {
        PlayFabClientAPI.GetCatalogItems(new GetCatalogItemsRequest(), result => {

            foreach(var catalogItem in result.Catalog) {
                Catalog.Add(catalogItem.ItemId,catalogItem);
                
                if(catalogItem.Tags[1]!="0"){//구매제한있는경우
                    if(!this.shop.ContainsKey(catalogItem.ItemId))
                        this.shop.Add(catalogItem.ItemId,0);

                    
                }

                if(catalogItem.Tags[2]!="0"){//구매제한있는경우
                    if(!this.shop.ContainsKey("refTime"+catalogItem.Tags[2])){
                        this.shop.Add("refTime"+catalogItem.Tags[2],0);
                    }
                    if(!this.shopRefTimes.ContainsKey("refTime"+catalogItem.Tags[2])){
                        this.shopRefTimes.Add("refTime"+catalogItem.Tags[2],int.Parse(catalogItem.Tags[2]));
                    }
                        
                
                }
                
            }
            // Make UnityIAP initialize
            InitializePurchasing();
    }

    // This is invoked manually on Start to initialize UnityIAP
    public void InitializePurchasing() {
        if (IsInitialized) {
            return;
        }


        // Create a builder for IAP service
        #if UNITY_ANDROID
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance(AppStore.GooglePlay));

        #elif UNITY_IOS
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance(AppStore.AppleAppStore));
        #endif

        // Register each item from the catalog
        foreach (var item in Catalog.Values) {
            builder.AddProduct(item.ItemId, ProductType.Consumable);
        }

        // Trigger IAP service initialization
        UnityPurchasing.Initialize(this, builder);
    }

    // We are initialized when StoreController and Extensions are set and we are logged in
    public bool IsInitialized {
        get {
            return m_StoreController != null && Catalog != null;
        }
    }

    // This is automatically invoked automatically when IAP service is initialized
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions) {
        m_StoreController = controller;
        m_ExtensionProvider = extensions;


        //     //
    }

    // This is automatically invoked automatically when IAP service failed to initialized
    public void OnInitializeFailed(InitializationFailureReason error) {
        OnInitializeFailed(error, null);
    }
    public void OnInitializeFailed(InitializationFailureReason error, string message) {
    } 

    // This is automatically invoked automatically when purchase failed
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason) {
    }

    // This is invoked automatically when successful purchase is ready to be processed
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) {
        // NOTE: this code does not account for purchases that were pending and are
        // delivered on application start.
        // Production code should account for such case:

        if (!IsInitialized) {
            return PurchaseProcessingResult.Complete;
        }

        // Test edge case where product is unknown
        if (e.purchasedProduct == null) {
            return PurchaseProcessingResult.Complete;
        }

        // Test edge case where purchase has no receipt
        if (string.IsNullOrEmpty(e.purchasedProduct.receipt)) {
            return PurchaseProcessingResult.Complete;
        }


        #if UNITY_ANDROID
            // Deserialize receipt
            var googleReceipt = GooglePurchase.FromJson(e.purchasedProduct.receipt);

            // Invoke receipt validation
            // This will not only validate a receipt, but will also grant player corresponding items
            // only if receipt is valid.
            PlayFabClientAPI.ValidateGooglePlayPurchase(new ValidateGooglePlayPurchaseRequest() {
                // Pass in currency code in ISO format
                CurrencyCode = e.purchasedProduct.metadata.isoCurrencyCode,
                // Convert and set Purchase price
                PurchasePrice = (uint)(e.purchasedProduct.metadata.localizedPrice * 100),
                // Pass in the receipt
                ReceiptJson = googleReceipt.PayloadData.json,
                // Pass in the signature
                Signature = googleReceipt.PayloadData.signature
            }, PurchaseComplete,
            );
            return PurchaseProcessingResult.Complete;

        #elif UNITY_IOS
            // Deserialize receipt
            var iOSReceipt = iOSPurchase.FromJson(e.purchasedProduct.receipt);

            // Invoke receipt validation
            // This will not only validate a receipt, but will also grant player corresponding items
            // only if receipt is valid.
            PlayFabClientAPI.ValidateIOSReceipt(new ValidateIOSReceiptRequest() {
                // Pass in currency code in ISO format
                CurrencyCode = e.purchasedProduct.metadata.isoCurrencyCode,
                // Convert and set Purchase price
                PurchasePrice = (int)(e.purchasedProduct.metadata.localizedPrice * 100),
                // Pass in the receipt
                ReceiptData = iOSReceipt.Payload
                // Pass in the signature
            }, PurchaseCompleteIOS,
            );
            return PurchaseProcessingResult.Complete;

        #endif
    }

    void PurchaseComplete(ValidateGooglePlayPurchaseResult result) {
        if(result!=null){
            result.Fulfillments.ForEach(fulfillment => {
                fulfillment.FulfilledItems.ForEach(item => {

                    this.ProcessShopCount(item.ItemId);


                    float price = float.Parse(Catalog[item.ItemId].Tags[0]);
                    price *= PRICE_MULTIPLIER;

                    switch(item.ItemId){
                        case "special_0004"://광고 제거의 경우
                            this.PlayerSetWealth(14,1);//바로 적용
                        break;
                        case "dia_0001":case "dia_0002":case "dia_0003":case "dia_0004":case "dia_0005":case "dia_0006":case "dia2_0001":case "dia2_0002":case "dia2_0003":case "dia2_0004":case "dia2_0005":case "dia2_0006":
                            Global.data.option.diaCount += (int)price;
                            SaveDicAdd("option",true);
                        break;
                    }

                    
                    this.Report("Purchase",(int)price);

                    
                });
            });
        }
        Global.controller.SetBulb("Mail",true);
        
        Global.controller.SmallNotice("purchase_complete");
    }
    void PurchaseCompleteIOS(ValidateIOSReceiptResult result) {
        if(result!=null){
            result.Fulfillments.ForEach(fulfillment => {
                fulfillment.FulfilledItems.ForEach(item => {

                    this.ProcessShopCount(item.ItemId);


                    float price = float.Parse(Catalog[item.ItemId].Tags[0]);
                    price *= PRICE_MULTIPLIER;

                    switch(item.ItemId){
                        case "special_0004"://광고 제거의 경우
                            this.PlayerSetWealth(14,1);//바로 적용
                        break;
                        case "dia_0001":case "dia_0002":case "dia_0003":case "dia_0004":case "dia_0005":case "dia_0006":case "dia2_0001":case "dia2_0002":case "dia2_0003":case "dia2_0004":case "dia2_0005":case "dia2_0006":
                            Global.data.option.diaCount += (int)price;
                            SaveDicAdd("option",true);
                        break;
                    }

                    
                    this.Report("Purchase",(int)price);

                    
                });
            });
        }
        Global.controller.SetBulb("Mail",true);
        
        Global.controller.SmallNotice("purchase_complete");
    }


    public void ProcessShopCount(string itemId,int count=1){
        if(this.shop.ContainsKey(itemId)){
            this.shop[itemId] += count;
            SaveDicAdd("shop",true);
        }
        
        if(this.inEditor)
            this.shop.SyncInspectorFromDictionary();
    }

    // This is invoked manually to initiate purchase
    public void BuyProductID(string productId) {
        #if UNITY_EDITOR
            ValidateGooglePlayPurchaseResult result = new ValidateGooglePlayPurchaseResult();
            result.Fulfillments = new List<PurchaseReceiptFulfillment>();
            result.Fulfillments.Add(new PurchaseReceiptFulfillment());
            result.Fulfillments[0].FulfilledItems = new List<ItemInstance>();
            result.Fulfillments[0].FulfilledItems.Add(new ItemInstance());
            result.Fulfillments[0].FulfilledItems[0].ItemId = productId;
            this.PurchaseComplete(result);

        #elif UNITY_IOS
            
            // If IAP service has not been initialized, fail hard
            if (!IsInitialized) throw new Exception("iOS IAP Service is not initialized!");

            // Pass in the product id to initiate purchase
            m_StoreController.InitiatePurchase(productId);
        #else
            // If IAP service has not been initialized, fail hard
            if (!IsInitialized) throw new Exception("Andoroid IAP Service is not initialized!");

            // Pass in the product id to initiate purchase
            m_StoreController.InitiatePurchase(productId);
        #endif

    }

    
}


public class JsonData {
    // JSON Fields, ! Case-sensitive

    public string orderId;
    public string packageName;
    public string productId;
    public long purchaseTime;
    public int purchaseState;
    public string purchaseToken;
}

public class PayloadData {
    public JsonData JsonData;

    // JSON Fields, ! Case-sensitive
    public string signature;
    public string json;

    public static PayloadData FromJson(string json) {
        var payload = JsonUtility.FromJson<PayloadData>(json);
        payload.JsonData = JsonUtility.FromJson<JsonData>(payload.json);
        return payload;
    }
}

public class GooglePurchase {
    public PayloadData PayloadData;

    // JSON Fields, ! Case-sensitive
    public string Store;
    public string TransactionID;
    public string Payload;

    public static GooglePurchase FromJson(string json) {
        var purchase = JsonUtility.FromJson<GooglePurchase>(json);
        purchase.PayloadData = PayloadData.FromJson(purchase.Payload);
        return purchase;
    }
}

public class iOSPurchase {

    // JSON Fields, ! Case-sensitive 
    public string Store;
    public string TransactionID;
    public string Payload;
    public static iOSPurchase FromJson(string json) {
        var purchase = JsonUtility.FromJson<iOSPurchase>(json);
        return purchase;
    } 
}