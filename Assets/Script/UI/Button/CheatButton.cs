using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CheatButton : ButtonAnimation
{
    [SerializeField]
    private string cheat = "";
    [SerializeField]
    private GameObject obj;
    

    private ButtonAnimation buttonAnimation; 
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    
    public override void Execute()
    {
        switch(this.cheat){
           case "death":
                Global.player.hp=0;
           break;
           case "jump":
                Global.player.SetStatus("jump",true);
           break;
           case "condition":
                var c = Instantiate(obj, Vector3.zero, Quaternion.identity);

                c.transform.parent = Global.player.transform;
                c.transform.localScale = new Vector3(1, 1, 1);
                c.transform.localPosition = new Vector3(0,0,-1);
           break;
           case "skill":
                Global.player.UseActive(0);
           break;
           case "result":
               Global.controller.MissionEnd("search","failed",1);
               
           break;
           case "mission":
               Global.loadWindow.open(()=>{
                    Global.controller.WindowOnOff("");

                   
                    SceneManager.LoadScene("defence");

                    Global.loadWindow.close(()=>{
                        
                    });
                });
           break;
           case "giveAll":
                Global.data.GiveAllActive();
                Global.data.GiveAllItems();
                
                for(int i=0;i<Global.data.map.Count;i++){
                    Global.data.map[i].open = true;
                    Global.data.map[i].clear = true;
                }
           break;
           case "allMap":
                for(int i=0;i<Global.data.map.Count;i++){
                    Global.data.map[i].open = true;
                    Global.data.map[i].clear = true;
                }
            break;
           case "sleep":
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
           break;
           case "ads":
            Global.googleAds.ShowRewardedAd();
           break;
       }
    }
}
