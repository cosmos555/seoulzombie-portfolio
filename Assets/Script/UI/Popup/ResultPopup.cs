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

public class ResultPopup : Popup
{
    private string type,result;
    private int level,idx=0;

    
    private float appearTime = 0f;
    private float appearTerm = 600f;

    [SerializeField]
    private GameObject success, failed, complete,win,defeat,draw,reward, stuffButton,wealth1,wealth2,wealth3,wealth4,wealth5;
    [SerializeField]
    private TMPro.TextMeshProUGUI price,nextPrice;
    [SerializeField]
    private ReenterButton reenterButton,nextEnterButton;
    [SerializeField]
    private Toggle breakthroughToggle;
    [SerializeField]
    private MoveMapButton comebackButton;
    [SerializeField]
    private LocalizeStringEvent goldReward,raidScore,pvpScore;

    private MapManager mapManager;

    private List<Stuff> list;

    
    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        list = new List<Stuff>();

        bool eventReward = false;
            
            
        this.mapManager = GameObject.Find("Map Manager").gameObject.GetComponent<MapManager>();

        //드랍템 흡수
        var drops = GameObject.FindGameObjectsWithTag("Drop");
        foreach(var drop in drops){
            drop.GetComponent<Drop>().Acquired(Global.player.GetComponent<Collider2D>());
        }

        this.comebackButton.mapNo = Global.data.mapNoBefore;

       
        long value = 0;
        if(type=="search") {
            if(result=="success")
            {


                value = 100 * level;
                Stuff stuff = new Stuff();    
                stuff.type = "wealth";
                stuff.value = 4;
                stuff.count = value;
                list.Add(stuff);
                Global.data.PlayerGetWealth(4,(int)value);

                value = 400 * level;
                stuff = new Stuff();
                stuff.type = "wealth";
                stuff.value = 5;
                stuff.count = value;
                list.Add(stuff);
                Global.data.PlayerGetWealth(5,(int)value);

                Global.data.QuestCheckByNo(12);

                //티켓 소모


                //정찰레벨 상승
                if(level>Global.data.wealth.search_level){
                    Global.data.PlayerSetWealth(70,level);
                }

                
                if(level<Global.info.SearchMaxLevel)
                {
                    breakthroughToggle.gameObject.SetActive(true);
                    nextEnterButton.gameObject.SetActive(true);
                    nextEnterButton.type = type;
                    nextEnterButton.level = level+1;

                    PlayerPrefs.SetInt("SearchLevel",level+1);

                    if(Global.data.searchBreak){
                        breakthroughToggle.isOn = true;
                        nextEnterButton.AutoExecute(true);
                        comebackButton.AutoExecute(false);
                    }
                    else{
                        breakthroughToggle.isOn = false;
                        nextEnterButton.AutoExecute(false);
                        comebackButton.AutoExecute(true);
                    }
                }
                else {
                    breakthroughToggle.gameObject.SetActive(false);
                    nextEnterButton.gameObject.SetActive(false);
                }

                //티켓 없으면 돌파 끄기
                if(Global.data.wealth.free_ticket_search + Global.data.wealth.ticket_search <=0){
                    breakthroughToggle.isOn = false;
                    nextEnterButton.AutoExecute(false);
                    comebackButton.AutoExecute(true);
                }
                
                Global.soundManager.Play("ResultSuccess");
                eventReward = true;
            }
            else{
                Global.soundManager.Play("ResultFailed");
                //티켓 돌려주기
                Global.data.PlayerGetWealth(7,1);
            }
            

            price.text = "<sprite=8> - 1";
            nextPrice.text = "<sprite=8> - 1";
            wealth1.SetActive(true);
        }
        else if(type=="defence") {

                    
                //     // stuff.type = "active";
                //     // stuff.value = 1;
                //     // list.Add(stuff);
                //     //Global.data.active[1].count++;

                value = 10 * level;
                Stuff stuff = new Stuff();
                stuff.type = "wealth";
                stuff.value = 13;
                stuff.count = value;
                list.Add(stuff);
                Global.data.PlayerGetWealth(13,(int)value);


                Global.data.QuestCheckByNo(13);

            
            price.text = "<sprite=9> - 1";
            nextPrice.text = "<sprite=9> - 1";
            wealth2.SetActive(true);

            //최대웨이브
            if(level>Global.data.wealth.defence_wave){
                Global.data.PlayerSetWealth(71,level);
            }

            Global.soundManager.Play("ResultSuccess");
            eventReward = true;
        }
        else if(type=="mine") {
            
            price.text = "<sprite=10> - 1";
            nextPrice.text = "<sprite=10> - 1";
            wealth3.SetActive(true);

            value = mapManager.Score;
            Stuff stuff = new Stuff();    
            stuff.type = "wealth";
            stuff.value = 1;
            stuff.count = value;
            list.Add(stuff);


            if(Global.data.wealth.mine_gold<mapManager.Score){
                Global.data.PlayerSetWealth(72,(int)mapManager.Score);
            }

            Global.soundManager.Play("ResultSuccess");
            eventReward = true;
        }
        else if(type=="raid") {
            price.text = "<sprite=11> - 1";
            nextPrice.text = "<sprite=11> - 1";
            wealth4.SetActive(true);

            float x = mapManager.Score;
            value = Mathf.FloorToInt(10000f*Mathf.Pow(x,0.55f));
            value += 10000000;  //기본값
            Stuff stuff = new Stuff();
            stuff.type = "wealth";
            stuff.value = 3;
            stuff.count = value;
            list.Add(stuff);
            Global.data.PlayerGetExp(value);

            raidScore.StringReference.Arguments = new[]{new {value=Calc.NumberStr(mapManager.Score)}};
            raidScore.RefreshString();
            
            
            raidScore.gameObject.SetActive(true);

            if(mapManager.Score<10000) mapManager.Score = 10000;

            if(Global.data.wealth.raid_highscore<mapManager.Score){
                Global.data.PlayerSetWealth(80,mapManager.Score);
            }
            Global.data.SetScore("RaidScore",(int)(mapManager.Score/10000));

            Global.soundManager.Play("ResultSuccess");
            eventReward = true;
        }
        else if(type=="pvp"){
            
            price.text = "<sprite=12> - 1";
            nextPrice.text = "<sprite=12> - 1";
            wealth5.SetActive(true);


            if(result=="win")
            {
                Stuff stuff = new Stuff();    
                stuff.type = "wealth";
                stuff.value = 2;
                stuff.count = 1000;
                list.Add(stuff);
                Global.data.PlayerGetWealth(2,1000);
                
                if(level < 10) level = 10;
                if(level > 100) level = 100;
                Global.data.PlayerGetWealth(85,level);
                Global.data.UpdatePvpScore(true);
                
                Global.soundManager.Play("ResultSuccess");
            }
            else if(result=="failed"){
                
                Global.soundManager.Play("ResultFailed");
                
                if(level > -5) level = -5;
                if(level < -50) level = -50;
                Global.data.PlayerGetWealth(85,level);
                if(Global.data.wealth.pvp_score < 1) Global.data.PlayerSetWealth(85,1);
                Global.data.UpdatePvpScore(true);
            }
            else if(result=="draw"){
                
                Global.soundManager.Play("ResultFailed");
            }

            pvpScore.StringReference.Arguments = new[]{new {value=Global.data.wealth.pvp_score.ToString("#,#0")}};
            pvpScore.RefreshString();
            
            pvpScore.gameObject.SetActive(true);


            eventReward = true;
        }


        //이벤트 리워드
        if(eventReward){
            if(Global.data.wealth.daily<=20241130){
                Stuff stuff = new Stuff();    
                stuff.type = "wealth";
                stuff.value = 60;
                stuff.count = 1;
                list.Add(stuff);
                Global.data.PlayerGetWealth(60,1);
            }
        }


        reenterButton.type = type;
        reenterButton.level = level;

        Global.data.SaveDicAdd("wealth",true);
    }


    protected override void StartEnd(){
        
        GameObject title = null;
        if(type=="search"){
            if(result=="success"){
                success.SetActive(true);
                title = success;
            }
            else{
                failed.SetActive(true);
                title = failed;
            }
        }
        else if(type=="defence"){
            complete.SetActive(true);
            title = complete;
        }
        else if(type=="mine"){
            complete.SetActive(true);
            title = complete;
        }
        else if(type=="raid"){
            complete.SetActive(true);
            title = complete;
        }
        else if(type=="pvp"){
            if(result=="win"){
                win.SetActive(true);
                title = win;
            }
            else if(result=="failed"){
                defeat.SetActive(true);
                title = defeat;
            }
            else if(result=="draw"){
                draw.SetActive(true);
                title = draw;
            }
        }
        

        if(title!=null){
            title.transform.DOScale(new Vector3(0f,1f,1f),0f).OnComplete(()=>{
                title.transform.DOScale(new Vector3(1f,1f,1f),0.6f).SetEase(Ease.OutElastic).OnComplete(()=>{
                    
                });
            });
        }
    }
    // Update is called once per frame
    void OnGUI()
    {       
        float now = Time.time * 1000;

        if(now - appearTime > appearTerm) {
            if(idx<list.Count){
                GameObject p = Instantiate(this.stuffButton, new Vector3(0f,0f,0f), Quaternion.identity, reward.transform);
                
                StuffButton comp = p.GetComponent<StuffButton>();
                comp.stuff = list[idx];
                comp.OpenEffect();
                //OpenEffect
                appearTime = now;
                
                idx++;
            }
            else{
            }
        }
    }
    public void BreakthroughValue(){
        if(breakthroughToggle.isOn){
            Global.data.searchBreak = true;
            nextEnterButton.AutoExecute(true);
            comebackButton.AutoExecute(false);
        }
        else{
            Global.data.searchBreak = false;
            nextEnterButton.AutoExecute(false);
            comebackButton.AutoExecute(true);
        }
    }
    public void Set(string type,string result,int level)
    {
        this.type = type;
        this.result = result;
        this.level = level;
    }

    public void Quit(){
        Destroy(gameObject);
    }
}
