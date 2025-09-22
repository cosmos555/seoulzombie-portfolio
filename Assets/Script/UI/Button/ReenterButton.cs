using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ReenterButton : ButtonAnimation
{
    [SerializeField]
    public string type;
    [SerializeField]
    public int level;
    [SerializeField]
    private GameObject popup;

    [SerializeField]
    private QuickPreset quickPreset;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }
    void ExecuteEnter(){
        bool confirm = false;
        if(type=="search"){
            if(Global.data.wealth.free_ticket_search>0){
                Global.data.PlayerGetWealth(19,-1);
                confirm = true;
            }
            else if(Global.data.wealth.ticket_search>0){
                Global.data.PlayerGetWealth(7,-1);
                confirm = true;
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_search");
            }
        }
        else if(type=="defence"){
            if(Global.data.wealth.free_ticket_defence>0){
                Global.data.PlayerGetWealth(20,-1);
                confirm = true;
            }
            else if(Global.data.wealth.ticket_defence>0){
                Global.data.PlayerGetWealth(8,-1);
                confirm = true;
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_defence");
            }
        }
        else if(type=="mine"){
            if(Global.data.wealth.free_ticket_mine>0){
                Global.data.PlayerGetWealth(21,-1);
                confirm = true;
            }
            else if(Global.data.wealth.ticket_mine>0){
                Global.data.PlayerGetWealth(9,-1);
                confirm = true;
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_mine");
            }
        }
        else if(type=="raid"){
            if(Global.data.wealth.free_ticket_raid>0){
                Global.data.PlayerGetWealth(22,-1);
                confirm = true;
            }
            else if(Global.data.wealth.ticket_raid>0){
                Global.data.PlayerGetWealth(10,-1);
                confirm = true;
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_raid");
            }
        }
        else if(type=="pvp"){
            if(Global.data.wealth.free_ticket_pvp>0){
                Global.data.PlayerGetWealth(84,-1);
                confirm = true;
            }
            else if(Global.data.wealth.ticket_pvp>0){
                Global.data.PlayerGetWealth(83,-1);
                confirm = true;
            }
            else{
                Global.controller.SmallNotice("not_enough_ticket_pvp");
            }

        }

        if(confirm){
            Global.soundManager.Play("ClickSpecial");
            Global.player.Revival();
            Global.loadWindow.open(()=>{
                Global.controller.WindowOnOff("");
                if(popup!=null){
                    Destroy(popup);
                }
                Global.pause = false;
                
                if(type=="search"){
                    GameObject sceneData = Instantiate(Global.obj.sceneData, new Vector3(0f,0f,0f), Quaternion.identity);
                    sceneData.GetComponent<SceneData>().type = type;
                    sceneData.GetComponent<SceneData>().level = level;
                    sceneData.name = "SceneData";
                }
                else if(type=="defence")
                {
                    GameObject sceneData = Instantiate(Global.obj.sceneData, new Vector3(0f,0f,0f), Quaternion.identity);
                    sceneData.GetComponent<SceneData>().type = type;
                    int level = 1;
                    if(level < Global.data.wealth.defence_wave) level = Global.data.wealth.defence_wave;
                    sceneData.GetComponent<SceneData>().level = level;
                    sceneData.name = "SceneData";
                }
                
                if(quickPreset!=null){
                    Global.controller.QuickslotPreset.Set(quickPreset.Value,true,false);
                }
                
                Global.data.SaveDicAdd("wealth",true);

                SceneManager.LoadScene(type);

                Global.loadWindow.close(()=>{
                });
            });
        }
        else Global.soundManager.Play("ClickFailed");
    }
    public override void Execute()
    {
        MapManager mapManager = Global.controller.MapManager;
        if(mapManager != null){
            if(mapManager.Type==this.type){
                ExecuteEnter(); //이건 진 재입장이니까
            }
            else{
                switch(mapManager.Type){
                    case "search": case "defence": case "mine": case "raid": case "pvp":
                        Global.controller.Confirm("is_mission_exit").Callback = ()=>{
                            ExecuteEnter();
                        };
                    break;
                    default:
                        ExecuteEnter();
                    break;
                }
            }
            
        }
        
    }
}
