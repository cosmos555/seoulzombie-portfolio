using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RevivalButton : ButtonAnimation
{
    [SerializeField]
    private DeathNotice deathNotice;
    [SerializeField]
    private bool home = true;


    private float deathTime = 0f;
    public float DeathTime{get{return deathTime;}set{deathTime = value;}}

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();        
    }


    public override void Execute()
    {

        if(home){   //마을
            RevivalHome();
        }
        else {//이전맵
            var map = DB_Map.Entity(Global.data.MapNo-1);
            if(map!=null && Global.data.MapNo-1>0){
                Global.loadWindow.open(()=>{
                    

                    MapRect mapRect = map.mapRect as MapRect;
                    

                    Global.pause = false;

                    
                    GameObject sceneData = Instantiate(Global.obj.sceneData, new Vector3(0f,0f,0f), Quaternion.identity);
                    sceneData.GetComponent<SceneData>().mapNo = map.no;
                    sceneData.name = "SceneData";

                    Vector3 pos = Global.player.transform.position;
                    pos.x = mapRect.mapMinX + Calc.mapSideSize;
                    Global.player.transform.position = pos;


                    SceneManager.LoadScene(map.scene);
                    Global.player.Revival();
                    this.deathNotice.reset();

                    Global.loadWindow.close(()=>{
                    });
                });
            }
            else{
                RevivalHome();
            }
        }
    }

    void RevivalHome(){
        var map = DB_Map.Entity(0);
        if(map!=null){
            Global.loadWindow.open(()=>{
                MapRect mapRect = map.mapRect as MapRect;
                
                SceneManager.LoadScene(map.scene);
                Global.player.Revival();
                this.deathNotice.reset();

                Vector3 pos = Global.player.transform.position;
                pos.x = mapRect.mapMaxX - Calc.mapSideSize;
                Global.player.transform.position = pos;

                Global.loadWindow.close(()=>{
                });
            });
        }
    }
}
