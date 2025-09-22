using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class MoveMapButton : ButtonAnimation
{
    public int mapNo = 0;
    public int no = 0;
    [SerializeField]
    private LocalizeStringEvent text;
    public string name="";
    public GameObject lockImage;
    [SerializeField]
    private GameObject bossImage;
    private ButtonAnimation buttonAnimation; 
    private GameObject controller;
    [SerializeField]
    private GameObject popup;

    [SerializeField]
    private Text number;

    [SerializeField]
    private bool forced = false;

    [SerializeField]
    private bool revival = true;

    private void Start()
    {
        base.Start();
        
        if(this.name!=null){
            if(text!=null){
                text.StringReference.SetReference("MapGroupName", this.name);
                text.RefreshString();
            }
            
        }

        if(this.number!=null){
            this.number.text = this.no.ToString();
        }
        
    }
 
    void OnGUI(){
        base.OnGUI();

        if(this.lockImage != null){
            if(Global.data.map[this.mapNo].open) {
                if(this.lockImage.activeSelf == true)
                    this.lockImage.SetActive(false);
            }
            else {
                if(this.lockImage.activeSelf == false)
                    this.lockImage.SetActive(true);
            }
        }

        if(this.bossImage != null){
            if(Global.data.map[this.mapNo].clear) {
                if(this.bossImage.activeSelf == true)
                    this.bossImage.SetActive(false);
            }
            else {
                if(this.bossImage.activeSelf == false)
                    this.bossImage.SetActive(true);
            }
        }
        
    }

    void Move(DB_Map map){
        if(Global.data.map[map.no].open){
            if(Global.data.MapNo!=-1&&Global.data.MapNo>map.no)
                Global.controller.BreakthroughModeOff();

            if(Global.data.map[map.no].clear || forced){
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
                        if(popup!=null){
                            
                        }
                    });

                    if(popup!=null){
                        
                        if(revival) Global.player.Revival();
                        
                        this.popup.GetComponent<Popup>().Quit();
                    }
                });
            }
            else{
                GameObject n = Instantiate(Global.controller.ClearingPopup, new Vector3(0,0,0), Quaternion.identity,Global.controller.transform);
                n.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                n.GetComponent<ClearingPopup>().MapNo = this.mapNo;
            }

            
        }
        else {
            Global.controller.SmallNotice("need_before_map");
        }
    }
    public void ExecuteMove()
    {
        var map = DB_Map.Entity(this.mapNo);
        if(map!=null){
            Move(map);
        }
        else{
            map = DB_Map.Entity(0);
            Move(map);
        }
    }
    public override void Execute()
    {
        if(forced){
            ExecuteMove();
            return;
        }
        MapManager mapManager = Global.controller.MapManager;
        if(mapManager != null){
            switch(mapManager.Type){
                case "search": case "defence": case "mine": case "raid": case"pvp":
                    Global.controller.Confirm("is_mission_exit").Callback = ()=>{
                        ExecuteMove();
                    };
                break;
                default:
                    ExecuteMove();
                break;
            }
        }
        else ExecuteMove();
    }
}