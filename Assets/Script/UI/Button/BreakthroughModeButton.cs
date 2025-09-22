using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class BreakthroughModeButton : ButtonAnimation
{
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        if(this.toggleStatus){
            Global.controller.SmallNotice("breakthrough_mode_on");

            if(Global.data.MapNo!=-1){
                if(Global.data.map[Global.data.MapNo].clear){
                    int mapNo = 0;
                    for(int i=0;i<Global.data.map.Count;i++){
                        if(!Global.data.map[i].open)
                            break;
                        mapNo = Global.data.map[i].no;
                    }

                    this.ExecuteMove(mapNo);
                }
            }

        }
        else{
            Global.controller.SmallNotice("breakthrough_mode_off");
        }
        Global.controller.BreakthroughMode = this.toggleStatus;
    }

    public override void ExecuteEnd(){
    }


    void Move(DB_Map map){
        if(Global.data.map[map.no].open){

            MapRect mapRect = map.mapRect as MapRect;

            Global.loadWindow.open(()=>{
                Global.controller.WindowOnOff("");

                
                Global.pause = false;

                if(map.no!=0)
                {
                    GameObject sceneData = Instantiate(Global.obj.sceneData, new Vector3(0f,0f,0f), Quaternion.identity);
                    sceneData.GetComponent<SceneData>().mapNo = map.no;
                    sceneData.name = "SceneData";

                    Vector3 pos = Global.player.transform.position;
                    pos.x = mapRect.mapMinX + Calc.mapSideSize;
                    Global.player.transform.position = pos;
                }
                else{
                    Vector3 pos = Global.player.transform.position;
                    pos.x = mapRect.mapMaxX - Calc.mapSideSize;
                    Global.player.transform.position = pos;
                }

                
                SceneManager.LoadScene(map.scene);

                Global.loadWindow.close(()=>{
                    
                });

                
            });
            
        }
        else {
            Global.controller.SmallNotice("need_before_map");
        }
    }
    public void ExecuteMove(int mapNo)
    {
        var map = DB_Map.Entity(mapNo);
        if(map!=null){
            Move(map);
        }
        else{
            map = DB_Map.Entity(0);
            Move(map);
        }
    }
}
