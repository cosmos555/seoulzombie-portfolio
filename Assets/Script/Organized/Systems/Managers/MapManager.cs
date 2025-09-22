using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;


public class MapManager : MonoBehaviour
{
    // 맵 및 소환 관련 상수
    private const int DEFAULT_SUMMON_TERM = 1000; // 기본 소환 주기
    private const int MAP_DEFAULT_MIN_X = -1000; // 맵 기본 최소 X 좌표
    private const int MAP_DEFAULT_MAX_X = 1000; // 맵 기본 최대 X 좌표
    private const int DEFAULT_PVP_SCORE = 1000; // 기본 PVP 점수
    private const float SUMMON_CALCULATION_BASE = 1000f; // 소환 계산 기준값
    private const int MILLISECONDS_PER_SECOND = 1000; // 밀리초 단위 변환

    [HideInInspector] public GameObject player = null;
    public int summonTerm = DEFAULT_SUMMON_TERM;
    public int monsterCount = 50;
    public int mapNo = -1;  //필드가 아니라면 -1

    public MonsterRate[] monsterList;
    public MonsterRate[] bossList;

    [SerializeField]
    private GameObject clearingPopup;

    private float summonTick;
    [SerializeField]
    private int totalRate = 0,bossTotalRate = 0;

    [SerializeField]
    private int monsterCountNow = 0;

    [SerializeField]
    private int monsterGroupMin = 3, monsterGroupMax = 6;

    [SerializeField]
    private MonsterPoolManager monsterPoolManager;
    public MonsterPoolManager MonsterPoolManager{
        get{
            return monsterPoolManager;
        }
    }

    private int killCount = 0;
    private float killCountTime = 0f;
    private int monsterMin = 10;
    private float summonLevelTime = 0f;


    private MonsterCounter monsterCounter;

    private bool missionEnded = false;
    public bool MissionEnded{
        get{
            return missionEnded;
        }
    }

    private Go go;
    private MainCamera mainCam;
    private GameObject[] zombies;
    public GameObject boss;

    private RectTransform UIRect;

    private MissionTimer timer;
    private WaveCounter wave;

    [SerializeField]
    private long score;
    public long Score{
        get{return score;}
        set{score = value;}
    }

    private int mapMinX = 0, mapMaxX = 0, mapMinY = 0, mapMaxY = 0;
    public int MapMinX{
        get{return mapMinX;}
    }
    public int MapMaxX{
        get{return mapMaxX;}
    }
    public int MapMinY{
        get{return mapMinY;}
    }
    public int MapMaxY{
        get{return mapMaxY;}
    }

    private DB_Map mapInfo;
    
    [SerializeField]
    private GameObject[] obj;

    [SerializeField]
    private bool mission = false;
    public bool Mission{
        get{
            return mission;
        }
    }

    private int level;

    [SerializeField]
    private string type;
    public string Type{
        get{
            return type;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        

        Global.controller.MapManager = this;
        
        this.player = GameObject.Find("Player");

        
        this.mainCam = GameObject.Find("MainCamera").GetComponent<MainCamera>();

        this.UIRect = Global.controller.GetComponent<RectTransform>();

        this.timer = Global.controller.Timer;
        this.wave = Global.controller.Wave;

        this.monsterCounter = GameObject.Find("Monster Counter").GetComponent<MonsterCounter>();
        this.monsterCounter.mapManager = GetComponent<MapManager>();
        this.monsterCounter.Type = type;

        this.summonTick = 0f;

        
        this.timer.gameObject.SetActive(false);
        this.wave.gameObject.SetActive(false);

        //맵 초기 설정
        GameObject sceneData = GameObject.Find("SceneData");
        if(sceneData != null){
            SceneData data = sceneData.GetComponent<SceneData>();
            GameObject background = null;
            
            if(type=="field"){
                this.mapNo = data.mapNo;
                var map = DB_Map.Entity(this.mapNo);
                var backInfo = DB_Background.Entity(map.mapGroup);
                background = backInfo.prefab;
                if(map.monsterRate!=null){
                    MonsterRateList list = map.monsterRate as MonsterRateList;
                    this.monsterList = list.monster;
                    this.bossList = list.boss;
                }
                this.monsterCount = map.monsterCount;
                

                //지역 확보 컨텐츠
                if(!Global.data.map[this.mapNo].clear){
                    this.timer.gameObject.SetActive(true);
                    this.timer.TimerOn(300);
                    Global.data.map[this.mapNo].count = 0;
                }
                else{
                }

                //bgm재생
                Global.soundManager.PlayBGM("Field");

                this.summonLevelTime = Time.time;
                this.killCountTime = Time.time;

                //주인공 포커스
                this.mainCam.Focus(Global.player.gameObject,true);
            }
            else if(type=="search")
            {
                
                //정찰 맵 크기
                this.mapMinX = MAP_DEFAULT_MIN_X;
                this.mapMaxX = MAP_DEFAULT_MAX_X;

                level = data.level;

                Vector3 pos = new Vector3((this.mapMinX+this.mapMaxX)/2f,(this.mapMinY+this.mapMaxY)/2f,0f);

                Global.player.transform.position = pos;

                this.monsterList = new MonsterRate[5];
                this.bossList = new MonsterRate[5];
                
                background = DB_Background.Entity(Random.Range(0,DB_Background.CountEntities)).prefab;


                List<DB_Monster> monList = DB_Monster.GetEntitiesByKeyBoss(false);

                for(int i=0;i<5;i++){
                    int x = Random.Range(this.mapMinX,this.mapMaxX);
                    int y = Random.Range(this.mapMinY,this.mapMaxY);
                    
                    
                    GameObject mon = monList[Random.Range(0,monList.Count)].prefab;
                    GameObject boss = DB_Monster.Entity(Random.Range(0,DB_Monster.CountEntities)).prefab;

                    this.monsterList[i] = new MonsterRate();
                    this.bossList[i] = new MonsterRate();

                    this.monsterList[i].monster = mon;
                    this.monsterList[i].rate = 100;
                    this.monsterList[i].level = 1+(level-1)*10;

                    this.bossList[i].monster = boss;
                    this.bossList[i].rate = 100;
                    this.bossList[i].level = 1+(level-1)*10;
                    

                }
                this.monsterCounter.monsterCount = 0;
                this.monsterCounter.Clear = false;
                this.timer.gameObject.SetActive(true);
                this.timer.TimerOn(180);
            }
            else if(type=="defence"){
                
                level = data.level - 1;

                this.mapMinX = Calc.mapMinX;
                this.mapMaxX = Calc.mapMaxX;

                this.monsterCounter.monsterCount = level*20;

                background = DB_Background.Entity(Random.Range(0,DB_Background.CountEntities)).prefab;
            }
            
            
            Instantiate(background, new Vector3(0f,0f,0f), Quaternion.identity);

            Destroy(sceneData);

        }

        
        //이름 알림
        string mapName = "";
        bool mapNameLocal = true;

        if(this.mapNo!=-1){//맵넘버가 있을 때
            var map = DB_Map.Entity(this.mapNo);
            MapRect mapRect = map.mapRect as MapRect;
            this.mapMinX = mapRect.mapMinX;
            this.mapMaxX = mapRect.mapMaxX;
            this.mapMinY = mapRect.mapMinY;
            this.mapMaxY = mapRect.mapMaxY;

            //맵 이름
            mapName = map.name; //이건 마을을 위한 코드
        }


        if(type=="town"){
            this.mapNo = 0;
            //bgm재생
            Global.soundManager.PlayBGM("Town");
            Global.controller.SetHideOnMission(true);
            Global.controller.QuickslotPreset.Init();
        }
        else if(type=="field"){
            Global.controller.SetHideOnMission(true);
            Global.controller.QuickslotPreset.Init();
            DB_Map map = DB_Map.Entity(this.mapNo);
            DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
            
            
            mapName = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);
            mapNameLocal = false;
        }
        else if(type=="defence"){
            mapName = Str.LocalizedStr("MapName","defence");
            mapNameLocal = false;
            Global.controller.SetHideOnMission(false);

            
            Vector3 pos = Global.player.transform.position;
            pos.x = this.mapMinX + Calc.mapSideSize;
            Global.player.transform.position = pos;
            

            this.mapMaxX = 10;

           
            this.monsterList = new MonsterRate[5];
            this.bossList = new MonsterRate[5];

            List<DB_Monster> monList = DB_Monster.GetEntitiesByKeyBoss(false);

            for(int i=0;i<5;i++){
                int x = Random.Range(this.mapMinX,this.mapMaxX);
                int y = Random.Range(this.mapMinY,this.mapMaxY);

                GameObject mon = monList[Random.Range(0,monList.Count)].prefab;
                GameObject boss = DB_Monster.Entity(Random.Range(0,DB_Monster.CountEntities)).prefab;


                this.monsterList[i] = new MonsterRate();
                this.bossList[i] = new MonsterRate();


                this.monsterList[i].monster = mon;
                this.monsterList[i].rate = 100;
                this.monsterList[i].level = (level)*20 + 1;

                this.bossList[i].monster = boss;
                this.bossList[i].rate = 100;
                this.bossList[i].level = (level)*20 + 1;
                

            }

            this.monsterCounter.SetBossName(boss.GetComponent<Minion>().name);

            this.wave.gameObject.SetActive(true);
            this.wave.SetWave(level);

            //bgm재생
            Global.soundManager.PlayBGM("Defence");
        }
        else if(type=="search"){
            Global.controller.SetHideOnMission(false);
            mapName = Str.LocalizedStr("MapName","search") +" "+ level.ToString();
            mapNameLocal = false;

            //bgm재생
            Global.soundManager.PlayBGM("Search");
        }
        else if(type=="mine"){
            Global.controller.SetHideOnMission(false);
            this.mapMinX = MAP_DEFAULT_MIN_X;
            this.mapMaxX = MAP_DEFAULT_MAX_X;

            mapName = Str.LocalizedStr("MapName","mine");
            mapNameLocal = false;

            level = 1;

            Instantiate(DB_Background.Entity(Random.Range(0,DB_Background.CountEntities)).prefab, new Vector3(0f,0f,0f), Quaternion.identity);
            
            this.timer.gameObject.SetActive(true);
            this.timer.TimerOn(180);

            Vector3 pos = new Vector3((this.mapMinX+this.mapMaxX)/2f,(this.mapMinY+this.mapMaxY)/2f,0f);

            Global.player.transform.position = pos;


            //bgm재생
            Global.soundManager.PlayBGM("Mine");
        }
        else if(type=="raid"){
            Global.controller.SetHideOnMission(false);
            this.mapMinX = MAP_DEFAULT_MIN_X;
            this.mapMaxX = MAP_DEFAULT_MAX_X;

            mapName = Str.LocalizedStr("MapName","raid");
            mapNameLocal = false;

            level = 1;

            Instantiate(DB_Background.Entity(Random.Range(0,DB_Background.CountEntities)).prefab, new Vector3(0f,0f,0f), Quaternion.identity);
            
            this.timer.gameObject.SetActive(true);
            this.timer.TimerOn(120);

            Vector3 pos = new Vector3((this.mapMinX+this.mapMaxX)/2f,(this.mapMinY+this.mapMaxY)/2f,0f);

            Global.player.transform.position = pos;

            SummonBoss();
            boss.GetComponent<Monster>().Immortal = true;

            
            //bgm재생
            Global.soundManager.PlayBGM("Raid");
        }
        else if(type=="pvp"){
            Global.controller.SetHideOnMission(false);
            this.mapMinX = MAP_DEFAULT_MIN_X;
            this.mapMaxX = MAP_DEFAULT_MAX_X;

            mapName = Str.LocalizedStr("MapName","pvp");
            mapNameLocal = false;

            Instantiate(DB_Background.Entity(42).prefab, new Vector3(0f,0f,0f), Quaternion.identity);

            Vector3 pos = new Vector3(-100,(this.mapMinY+this.mapMaxY)/2f,0f);

            Global.player.transform.position = pos;


            Camera.main.transform.position = new Vector3(0,0,-999);
            Global.mainCamera.stop = true;
            Global.pause = true;
            
            if(800<Global.data.wealth.pvp_score && Global.data.wealth.pvp_score<1200){
                Global.data.GetLevelAroundLeaderboad((leaderboard)=>{
                    this.SetPvpEnemy(leaderboard);
                },10);
            }
            else{
                Global.data.GetPvpAroundLeaderboad((leaderboard)=>{
                    if(leaderboard.Count>1){
                        this.SetPvpEnemy(leaderboard);
                    }
                    else{
                        Global.data.GetLevelAroundLeaderboad((leaderboard)=>{
                            this.SetPvpEnemy(leaderboard);
                        },10);
                    }
                },10);
            }
            

            Global.soundManager.PlayBGM("Pvp");
            
        }


        //결장 능력치 조정 및 UI 설정
        if(type=="pvp"){
            Global.player.stat.mhpInc = 10f;
            Global.player.stat.defRate = 0.3f;
            Global.controller.status.gameObject.SetActive(false);
            Global.controller.GaugeForPvp.SetActive(true);
            Global.controller.Nickname.SetActive(false);
        }
        else{
            Global.player.stat.mhpInc = 0f;
            Global.player.stat.defRate = 0f;
            Global.controller.status.gameObject.SetActive(true);
            Global.controller.GaugeForPvp.SetActive(false);
            Global.controller.Nickname.SetActive(true);
        }
        
        
        Global.controller.MapNotice(mapName,mapNameLocal);


        //풀매니저에게 몬스터 리스트 전달
        if(this.monsterPoolManager != null)
            this.monsterPoolManager.SetMonsterPool(this.monsterList);
        
        //드랍템 흡수
        var drops = GameObject.FindGameObjectsWithTag("Drop");
        foreach(var drop in drops){
            drop.GetComponent<Drop>().Acquired(Global.player.GetComponent<Collider2D>());
        }
        Global.player.CallMinion();

        Global.player.ClearCondition();
        Global.player.ClearActive();
        Global.player.FullRecovery();


        // //채팅 서버 관련
        // else
        

        foreach(MonsterRate monsterRate in this.monsterList){
            this.totalRate += monsterRate.rate;
        }

        foreach(MonsterRate bossRate in this.bossList){
            this.bossTotalRate += bossRate.rate;
        }
        
        Global.data.MapNo = this.mapNo;

        if(type=="field"||type=="town"){
            GameObject.Find("Map Side Left").GetComponent<MapSide>().SetSide();
            GameObject.Find("Map Side Right").GetComponent<MapSide>().SetSide();
        }

        this.go = GameObject.Find("Go").GetComponent<Go>();

        this.go.OnOff(false);
        if(Global.player != null)
            Global.player.CallMinion();
    }

    void SetPvpEnemy(List<PlayerLeaderboardEntry> leaderboard){
        
        List<string> idList = new List<string>();
        List<string> nameList = new List<string>();
        
        foreach (var entry in leaderboard)
        {
            if(entry.PlayFabId != Global.data.PlayfabCharId){
                idList.Add(entry.PlayFabId);
                nameList.Add(entry.DisplayName);
            }
        }
        
        int idx = Random.Range(0,idList.Count);
        string enemyId = idList[idx];
        string enemyName = nameList[idx];
        int enemyLevel = 0;
        int enemyScore = 0;
        int enemyWeek = 0;
        int preset = 0;
        List<ActiveDC> activedc = new List<ActiveDC>();
        List<QuickSlotDC> quickslotdc = new List<QuickSlotDC>();

        Global.data.GetUserData(enemyId,new List<string> {"stat","equip","equipSkin","active","passive","pet","addedStat","quickslot","option","wealth"},(result)=>{

            GameObject enemyObject = Instantiate(this.bossList[0].monster, new Vector3(100,(this.mapMinY+this.mapMaxY)/2f,133), Quaternion.identity);
            Player enemy = enemyObject.GetComponent<Player>();
            
            foreach(var key in result.Data.Keys){
                switch(key){
                    case "stat":
                        enemy.stat = JsonUtility.FromJson<Stat>(result.Data[key].Value);
                        long exp = Calc.exp(enemy.stat); 
                        enemyLevel = Global.info.GetLevel(exp);
                        enemy.stat.defRate = 0.3f;
                        enemy.stat.mhpInc = 10f;
                    break;
                    case "addedStat":
                        enemy.aStat = JsonUtility.FromJson<Stat>(result.Data[key].Value);
                    break;
                    case "equip":
                        enemy.SetEquip(JsonUtility.FromJson<Equip>(result.Data[key].Value));
                    break;
                    case "equipSkin":
                        enemy.SetEquipSkin(JsonUtility.FromJson<Equip>(result.Data[key].Value));
                        if(enemy.equipSkin.hair == 0 || enemy.equipSkin.hair == -1) enemy.equipSkin.hair = 236;
                    break;
                    case "active":
                        activedc = JsonUtility.FromJson<Serialization<ActiveDC>>(result.Data[key].Value).ToList();
                    break;
                    case "quickslot":
                        quickslotdc = JsonUtility.FromJson<Serialization<QuickSlotDC>>(result.Data[key].Value).ToList();
                    break;
                    case "option":
                        UserOption option = JsonUtility.FromJson<UserOption>(result.Data[key].Value);
                        preset = option.pvpQuick;
                        enemyWeek = option.pvpweek;
                    break;
                    case "wealth":
                        Wealth wealth = JsonUtility.FromJson<Wealth>(result.Data[key].Value);
                        enemyScore = wealth.pvp_score;
                        if(wealth.pvp_score==0) enemyScore = DEFAULT_PVP_SCORE;
                    break;
                }
            }

            for(int i=preset*Calc.QuickslotMax;i<(preset+1)*Calc.QuickslotMax;i++){
                if(quickslotdc[i].value!=-1){
                    ActiveDC active = new ActiveDC();
                    active.no = quickslotdc[i].value;
                    active.count = 1;
                    active.upgrade = activedc[quickslotdc[i].value].upgrade;

                    enemy.active.Add(active);                      
                }
            }

            if(enemyWeek != Global.data.option.pvpweek){
                enemyScore = DEFAULT_PVP_SCORE;
            }
            
            level = (enemyScore - Global.data.wealth.pvp_score);


            enemy.RefEquip();
            enemy.target = Global.player.gameObject;
            enemy.attack = true;

            enemy.ReloadComplete();
        
            enemy.Name = "LV" + enemyLevel + " " + enemyName;

            Global.controller.P1Name.text = "LV" + Global.data.level + " " + Global.data.nickname;

            Global.controller.P2Name.text = "LV" + enemyLevel + " " + enemyName;
            Global.controller.P2ForPvp = enemy;


            Global.controller.P1Score.StringReference.Arguments = new[]{new {value=Global.data.wealth.pvp_score.ToString("#,#0")}};
            Global.controller.P1Score.StringReference.SetReference("UI_String", "nscore");
            Global.controller.P1Score.RefreshString();

            Global.controller.P2Score.StringReference.Arguments = new[]{new {value=enemyScore.ToString("#,#0")}};
            Global.controller.P2Score.StringReference.SetReference("UI_String", "nscore");
            Global.controller.P2Score.RefreshString();

            enemy.ClearActive();
            enemy.FullRecovery();
            
            this.timer.gameObject.SetActive(true);
            this.timer.TimerOn(60);


            Global.controller.PvpCountDown.gameObject.SetActive(true);
            Global.controller.PvpCountDown.StartCountDown(()=>{
                Global.mainCamera.stop = false;
                Global.pause = false;
                Global.controller.PvpCountDown.gameObject.SetActive(false);
            });

        });

    }

    void SetMapRect(){
        //맵크기 컨트롤 0이면 기본 값
        if(mapMinX == 0) this.mapMinX = Calc.mapMinX;
        if(mapMaxX == 0) this.mapMaxX = Calc.mapMaxX;
        if(mapMinY == 0) this.mapMinY = Calc.mapMinY;
        if(mapMaxY == 0) this.mapMaxY = Calc.mapMaxY;
    }

    // Update is called once per frame
    void Update()
    {
        if(Global.pause) return;
        var now = Time.time * MILLISECONDS_PER_SECOND;

        if(this.monsterList.Length>0){
            int term = this.summonTerm;
            if(this.mapNo>0){//필드인 경우
                
                if(this.summonTerm>200) monsterMin = 20;
                else if(this.summonTerm>181) monsterMin = 25;
                else if(this.summonTerm>166) monsterMin = 30;
                else if(this.summonTerm>153) monsterMin = 35;
                else if(this.summonTerm>142) monsterMin = 40;
                else if(this.summonTerm>133) monsterMin = 45;
                else if(this.summonTerm>125) monsterMin = 50;
                else if(this.summonTerm>117) monsterMin = 55;
                else if(this.summonTerm>111) monsterMin = 60;
                else if(this.summonTerm>105) monsterMin = 65;
                else monsterMin = 70;
                if(monsterCountNow<monsterMin) term = 0;
                
            }
            if(now - this.summonTick > term){
                
                bool confirm = true;
                //필드나 탐색에서는 보스가 있을 경우 소환 안함
                if(this.mapNo>0 || this.type=="search"){
                    if(this.boss!=null) confirm = false;
                }

                if(confirm) this.SummonMonster();
                this.summonTick = now;


            }
        }
        
        switch(type){
            case "field":
                if(this.timer.Ended){
                    
                    this.timer.TimerOff();
                    if(this.clearingPopup!=null){
                        GameObject popup = Instantiate(this.clearingPopup,Vector3.zero,Quaternion.identity,Global.controller.transform);
                        ClearingResultPopup popupScript = popup.GetComponent<ClearingResultPopup>();
                        Global.pause = true;
                        popupScript.MapNo = this.mapNo;
                        popupScript.Result = "failed";
                    }
                }
            break;
            case "search":
                if(this.timer.Ended){
                    Global.controller.MissionEnd(type,"failed",level);
                    this.timer.TimerOff();
                }
            break;
            case "defence":
                if(this.level == this.monsterCounter.monsterCount/20){
                
                    this.level ++;
                    this.wave.SetWave(this.level);
                }
                this.wave.SetCount(this.monsterCounter.monsterCount);
            break;
            case "mine":
                if(this.timer.Ended){
                    Global.controller.MissionEnd(type,"success",level);
                    this.timer.TimerOff();
                }
            break;
            case "raid":
                if(this.timer.Ended){
                    Global.controller.MissionEnd(type,"success",level);
                    this.timer.TimerOff();
                }
            break;
            case "pvp":

                if(!this.missionEnded)
                {
                    if(this.timer.Ended){
                        Global.controller.MissionEnd(type,"draw",level);
                        this.timer.TimerOff();
                        this.missionEnded = true;
                    }else if(Global.controller.P2ForPvp != null){
                        if(Global.controller.P2ForPvp.hp<=0){
                            
                            StartCoroutine(MissionEnd("win"));
                            this.timer.TimerOff();
                            this.missionEnded = true;
                        }
                    }
                    
                }
                
            break;
        }
        

        //보스 제어
        if(this.boss != null){
            Actor script = this.boss.GetComponent<Actor>();
            if(script.hp<=0){
                this.mainCam.Focus(boss,true);
                Global.soundManager.Play("FocusEvent");
                this.boss = null;
                this.monsterCounter.BossDown();

                if(this.timer.gameObject.activeSelf){
                    this.timer.TimerOff();
                }

                if(type=="field"){
                    Global.data.map[this.mapNo].clear = true;
                    if(Global.data.map[this.mapNo+1] != null) {
                        Global.data.map[this.mapNo+1].open = true;

                        DB_Map map = DB_Map.Entity(this.mapNo+1);
                        if(map.open){
                            DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
                
                            string name = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);

                            
                            SmallNotice n = Global.controller.SmallNotice("map_open",new[] {new{name=name}});
                            
                            Global.data.SaveDicAdd("map",true);
                            Global.data.SetProgress(this.mapNo);
                            Global.controller.Reposition();
                        }
                        
                    }

                    StartCoroutine(Clearing("success"));
                }
                else if(type=="search"){
                    StartCoroutine(MissionEnd("success"));
                }
                else if(type=="defence"){
                    Global.pause = true;
                    StartCoroutine(MissionEnd("success"));
                }
                
            }
        }
    }
    public void _Clearing(string result){
        Global.pause = true;
        StartCoroutine(Clearing(result));
    }
    public void _MissionEnd(string result){
        Global.pause = true;
        StartCoroutine(MissionEnd(result));
    }
    IEnumerator Clearing(string result){
        yield return new WaitForSeconds(3);
        if(this.clearingPopup!=null){
            GameObject popup = Instantiate(this.clearingPopup,Vector3.zero,Quaternion.identity,Global.controller.transform);
            ClearingResultPopup popupScript = popup.GetComponent<ClearingResultPopup>();
            popupScript.MapNo = this.mapNo;
            popupScript.Result = result;
        }
    }
    IEnumerator MissionEnd(string result)
    {
        
        //Print the time of when the function is first called.

        yield return new WaitForSeconds(3);

        //After we have waited 5 seconds print the time again.
        Global.controller.MissionEnd(type,result,level);
    }

    void SetSummonTerm(int countMin){
        this.summonTerm = 222;
        if(countMin!=0){
            float killSec = countMin / 60f;
            float summonCnt = (monsterGroupMin+monsterGroupMax)/2f;

            this.summonTerm = Mathf.FloorToInt(SUMMON_CALCULATION_BASE/(killSec/summonCnt));
        }
    }

    public void MonsterDie(){
        monsterCountNow -= 1;

        if(type=="field"){
            Global.data.map[this.mapNo].count += 1;
            Global.data.SaveDicAdd("map");

            float now = Time.time;
                
                
            this.killCount += 1;
            float sec = (now - this.killCountTime);
            if(sec>=10){
                float killOnSec = this.killCount/sec;
                if(killOnSec>0.00001f) this.summonTerm = Mathf.FloorToInt(SUMMON_CALCULATION_BASE/killOnSec);
                if(this.summonTerm>333) this.summonTerm = 333;

                if(sec>=60){
                    int killOnMin = Mathf.FloorToInt(killOnSec*60f);
                    if(this.mapNo >= Global.data.wealth.progress){
                        if(Global.data.wealth.kcMin < killOnMin){
                            Global.data.PlayerSetWealth(75,killOnMin);
                            Global.data.SaveDicAdd("wealth",true);
                        }
                    }

                    this.killCount = Mathf.FloorToInt(killOnSec*10f);
                    this.killCountTime = now-10f;
                }
            }
            

        } 
        else if(type=="search" || this.type=="defence" || this.type=="mine")
        {
            monsterCounter.monsterCount += 1;

        }
    }

    public bool SummonMonster(){

        int count = Random.Range(monsterGroupMin,monsterGroupMax);
        int nowCount = monsterCountNow;
        if(nowCount+count >= this.monsterCount)
            count = this.monsterCount - nowCount;
        if(count<0) count = 0;

        if(count>0){
        
            var dir = Random.Range(1,3);
            float x=0.0f;
            float y=Random.Range(-177f,77f);

            float cameraWidth = 400f;
            if(!Global.controller.SleepMode){
                var screenWidth = Camera.main.orthographicSize * Camera.main.aspect;
                if(screenWidth>cameraWidth) cameraWidth = screenWidth;
            }
                

            if(type=="defence") dir = 2;
            if(dir==1)  //왼쪽
                x = Global.player.transform.position.x - cameraWidth - Random.Range(0f,100f);
            else if(dir==2) //오른쪽
                x = Global.player.transform.position.x + cameraWidth + Random.Range(0f,100f);
            

            for(int i=0;i<count;i++){
                if(this.mapMaxX!=0 && this.mapMaxX-Calc.mapSideSize<x) x -= cameraWidth*2f;
                else if(this.mapMinX!=0 && this.mapMinX+Calc.mapSideSize>x) x += cameraWidth*2f;
                int r = Random.Range(1,this.totalRate+1);

                foreach(MonsterRate monsterRate in this.monsterList){
                    if(r<=monsterRate.rate){

                        if(this.monsterPoolManager!=null)
                        {
                            var monster = this.monsterPoolManager.GetObject(monsterRate.monster.name).GetComponent<Monster>();
                            monster.Level = monsterRate.level;
                            monster.transform.position = new Vector3(x+Random.Range(-50f,50f),y+Random.Range(-50f,50f),0);
                            monster.Init();
                            
                            if(this.mapNo!=-1){ //필드인 경우
                                monster.target = Global.player.gameObject;
                                monster.attack = true;
                                monster.InScroll = true;
                            }
                            
                                
                        }
                        else{
                            var monster = Instantiate(monsterRate.monster, new Vector3(x+Random.Range(-50f,50f),y+Random.Range(-50f,50f),0), Quaternion.identity).GetComponent<Monster>();

                            monster.Level = monsterRate.level;
                        }

                        break;
                    }
                    else
                    {
                        r -= monsterRate.rate;
                    }
                }

                //마인과 디펜스는 소환마다 레벨 계속 올림
                if(this.type=="mine"){
                    for(int j=0;j<this.monsterList.Length;j++){
                        this.monsterList[j].level +=1;
                    }
                }
                else if(this.type=="defence"){
                    for(int j=0;j<this.monsterList.Length;j++){
                        this.monsterList[j].level +=1;
                        this.bossList[j].level +=1;
                    }
                        
                    //     //mon.GetComponent<Monster>().Level = level*5;
                }
            }
            

            monsterCountNow += count;
            return true;
        }
        else{
            return false;
        }
    }

    public void SummonBoss(){
        SummonBoss(false);
    }
    public void SummonBoss(bool forRaid){
        if(bossList.Length>0){
            if(this.boss == null){

                var dir = Random.Range(1,3);
                var x=0.0f;

                float cameraWidth = 400f;
                if(!Global.controller.SleepMode){
                    var screenWidth = Camera.main.orthographicSize * Camera.main.aspect;
                    if(screenWidth>cameraWidth) cameraWidth = screenWidth;
                }

         
                if(dir==1)  //왼쪽
                    x = Global.player.transform.position.x + cameraWidth + Random.Range(0f,100f);
                else if(dir==2) //오른쪽
                    x = Global.player.transform.position.x - cameraWidth - Random.Range(0f,100f);


                int r = Random.Range(1,this.bossTotalRate+1);

                foreach(MonsterRate bossRate in this.bossList){
                    if(r<=bossRate.rate){
                        boss = Instantiate(bossRate.monster, new Vector3(x,Random.Range(-177,77),133), Quaternion.identity);
                        Monster bMonster = boss.GetComponent<Monster>();

                        if(!bMonster.Boss)
                        {
                            bMonster.Boss = true;
                            bMonster.Level = bossRate.level;
                            bMonster.attackRange *= 2;
                            //보스 크기 키우기
                            Vector3 scale = boss.transform.localScale;
                            scale *= 1.5f;
                            boss.transform.localScale = scale;
                        }
                        bMonster.attack = true;

                        if(this.type=="raid"){
                            bMonster.ForRaid = true;
                            bMonster.Level = Global.data.level;
                        }
                        else{
                            if(bMonster.Level>260){
                                ActiveDC active = new ActiveDC();
                                active.no = 103;
                                active.count = 1;
                                bMonster.active.Add(active);
                            }
                            if(bMonster.Level>360){
                                ActiveDC active = new ActiveDC();
                                active.no = 105;
                                active.count = 1;
                                bMonster.active.Add(active);
                            }
                            if(bMonster.Level>460){
                                ActiveDC active = new ActiveDC();
                                active.no = 106;
                                active.count = 1;
                                bMonster.active.Add(active);
                            }
                        }

                        
                        bMonster.target = player;
                        this.mainCam.Focus(boss,true);
                        Global.soundManager.Play("FocusEvent");
                        

                        Global.controller.Boss = bMonster;
                        this.monsterCounter.SetBossName(bMonster.name);
                        break;
                    }
                    else
                    {
                        r -= bossRate.rate;
                    }
                }
            }
        }
    }
}
