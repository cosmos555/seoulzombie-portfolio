using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class MonsterCounter : MonoBehaviour
{
    [SerializeField]
    private GameObject summonButton;

    [SerializeField]
    private GameObject hpName,countName;


    [SerializeField]
    private Gauge bossHPGauge,countGauge;

    private Actor bossActor;


    private string bossName;

    public int mapNo = 0;
    public int monsterCount = 0;

    private bool clear = false;
    public bool Clear{
        get{
            return clear;
        }
        set{
            clear = value;
        }
    }

    public MapManager mapManager;

    [SerializeField]
    private string type;
    public string Type{
        get{
            return type;
        }
        set{
            type = value;
        }
    }
    
    private int goal = 0;

    private bool boss = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if(type=="field"){
            
            this.mapNo = Global.data.MapNo;
            this.goal = DB_Map.Entity(this.mapNo).goal;

            if(!Global.data.map[this.mapNo].clear)
            {
                if(this.goal>0){
                    GaugeControl();
                }
                else{
                    if(this.countName.activeSelf) this.countName.SetActive(false);
                    if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
                    if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
                }
            }
            else{
                if(this.countName.activeSelf) this.countName.SetActive(false);
                if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
                if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
                if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
                if(this.hpName.activeSelf) this.hpName.SetActive(false);
            }
        }
        else if(type=="search"){
            if(!clear){
                this.goal = 100;
                if(this.goal>0){
                    GaugeControl();
                }
                else{
                    if(this.countName.activeSelf) this.countName.SetActive(false);
                    if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
                    if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
                }
            }
            else{
                if(this.countName.activeSelf) this.countName.SetActive(false);
                if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
                if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
                if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
                if(this.hpName.activeSelf) this.hpName.SetActive(false);
            }
        }
        else if(type=="defence"){
            this.boss = true;
            if(this.countName.activeSelf) this.countName.SetActive(false);
            if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
            if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
            if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
            if(this.hpName.activeSelf) this.hpName.SetActive(false);
        }
        else if(type=="raid"){
            this.boss = true;
            if(this.countName.activeSelf) this.countName.SetActive(false);
            if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
            if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
        }
        else{
            if(this.countName.activeSelf) this.countName.SetActive(false);
            if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
            if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
            if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
            if(this.hpName.activeSelf) this.hpName.SetActive(false);
        }

        BossGaugeControl();
    }
    
    void BossGaugeControl(){
        if(this.boss){
            if(this.mapManager.boss!=null){

                if(this.bossActor==null) this.bossActor = this.mapManager.boss.GetComponent<Actor>();
                long mhp = Calc.ResultStat(this.bossActor.stat,"mhp");
                long hp = this.bossActor.hp;

                if(this.type=="raid"){
                    mhp = Global.data.wealth.raid_highscore;
                    hp = this.mapManager.Score;
                }


                this.bossHPGauge.SetGauge(mhp);
                this.bossHPGauge.SetValue(hp);

                float rate = 1f;
                if(mhp>0) rate = (float)hp/(float)mhp;
                if(rate > 1f) {

                } 
                else
                {
                    if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
                    if(!this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(true);
                    if(!this.hpName.activeSelf) this.hpName.SetActive(true);
                }
            }
            else{
                if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
                if(this.hpName.activeSelf) this.hpName.SetActive(false);
            }
        }
        else {
            if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
            if(this.hpName.activeSelf) this.hpName.SetActive(false);
        }
    }

    void GaugeControl(){

        if(type=="field") this.monsterCount = Global.data.map[this.mapNo].count;
                

        float rate = 0f;
        rate = (float)this.monsterCount/(float)this.goal;
        if(rate >= 1f) {
            if(this.mapManager.bossList.Length>0){
                if(this.countName.activeSelf) this.countName.SetActive(false);
                if(this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(false);
                if(!this.summonButton.activeSelf) this.summonButton.SetActive(true);
            }
            rate = 1f;
            this.monsterCount = this.goal;
            if(type=="search" || type=="field") SummonBoss();//정찰 및 확보
        }
        else
        {
            if(!this.countName.activeSelf) this.countName.SetActive(true);
            if(!this.countGauge.gameObject.activeSelf) this.countGauge.gameObject.SetActive(true);
            if(this.summonButton.activeSelf) this.summonButton.SetActive(false);
        }

        this.countGauge.SetGauge(this.goal);
        this.countGauge.SetValue(this.monsterCount);

    }

    public void SetBossName(string name){
        this.hpName.GetComponent<Text>().text = Str.LocalizedStr("MonsterName",name);
    }

    public void BossDown(){
        clear=true;
        this.bossActor=null;
        if(this.bossHPGauge.gameObject.activeSelf) this.bossHPGauge.gameObject.SetActive(false);
        if(this.hpName.activeSelf) this.hpName.SetActive(false);
    }

    public void SummonBoss(){
        this.boss = true;
        this.summonButton.SetActive(false);
        this.mapManager.SummonBoss();
    }
}
