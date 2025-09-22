using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SweepButton : ButtonAnimation
{
    [SerializeField]
    private string type;
    [SerializeField]
    private bool isLock = true;

    [SerializeField]
    private long level;
    public long Level {
        get{return level;}
        set{level = value;}
    }

    [SerializeField]
    private GameObject lockImage;

    private int raidLoadCount = 0;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();

        if(raidLoadCount>=1){
            raidLoadCount=0;
            Global.controller.LoadWindow.Disappear();
        }
    }

    public void Lock(bool status){
        this.lockImage.SetActive(status);
        this.isLock = status;
    }

    public override void Execute()
    {
        if(!isLock){
            
            
            bool confirm = true;

            if(type=="search"){
                

                if(Global.data.wealth.free_ticket_search>0)
                    Global.data.PlayerGetWealth(19,-1);
                else if(Global.data.wealth.ticket_search>0)
                    Global.data.PlayerGetWealth(7,-1);
                else confirm = false;
            }
            else if(type=="defence"){

                if(Global.data.wealth.free_ticket_defence>0)
                    Global.data.PlayerGetWealth(20,-1);
                else if(Global.data.wealth.ticket_defence>0)
                    Global.data.PlayerGetWealth(8,-1);
                else confirm = false;
                
            }
            else if(type=="mine"){
                
                
                if(Global.data.wealth.free_ticket_mine>0)
                    Global.data.PlayerGetWealth(21,-1);
                else if(Global.data.wealth.ticket_mine>0)
                    Global.data.PlayerGetWealth(9,-1);
                else confirm = false;
                
            }
            else if(type=="raid"){
                

                if(Global.data.wealth.free_ticket_raid>0)
                    Global.data.PlayerGetWealth(22,-1);
                else if(Global.data.wealth.ticket_raid>0)
                    Global.data.PlayerGetWealth(10,-1);
                else confirm = false;

                
            }

            if(confirm){
                List<Stuff> list = new List<Stuff>();
                
                if(type=="search"){
                    long value = 100 * level;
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
                }
                else if(type=="defence"){


                    long value = 10 * level;
                    Stuff stuff = new Stuff();
                    stuff.type = "wealth";
                    stuff.value = 13;
                    stuff.count = value;
                    list.Add(stuff);
                    Global.data.PlayerGetWealth(13,(int)value);

                    Global.data.QuestCheckByNo(13);
                }
                else if(type=="mine"){

                    int value = Global.data.wealth.mine_gold;
                    Stuff stuff = new Stuff();    
                    stuff.type = "wealth";
                    stuff.value = 1;
                    stuff.count = value;
                    list.Add(stuff);
                    Global.data.PlayerGetWealth(1,value);
                }
                else if(type=="raid"){
                    long x = Global.data.wealth.raid_highscore;
                    long value = Mathf.FloorToInt(10000f*Mathf.Pow(x,0.55f));
                    value += 10000000;  //기본값
                    Stuff stuff = new Stuff();    
                    stuff.type = "wealth";
                    stuff.value = 3;
                    stuff.count = value;
                    list.Add(stuff);
                    Global.data.PlayerGetExp(value);


                    Global.controller.LoadWindow.Appear();
                    //     //Global.controller.LoadWindow.Disappear();
                    Global.data.SetScore("RaidScore",(int)(x/10000),()=>{
                        this.raidLoadCount++;
                    });


                }

                if(Global.data.wealth.daily<=20240229){
                    Stuff stuff = new Stuff();    
                    stuff.type = "wealth";
                    stuff.value = 60;
                    stuff.count = 1;
                    list.Add(stuff);

                    Global.data.PlayerGetWealth(60,1);
                }
                
                Global.data.SaveDicAdd("wealth",true);

                GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
                popup.GetComponent<LightRewardPopup>().Rewards = list;
                
                Global.soundManager.Play("ClickSpecial");
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_"+type);
                Global.soundManager.Play("ClickFailed");
            }
            

        }
    }
}
