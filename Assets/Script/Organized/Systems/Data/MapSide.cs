using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapSide : MonoBehaviour
{
    public string side;
    [SerializeField]
    private MapManager mapManager;
    private int mapNo;

    private bool open = true;
    
    private float bounceTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetSide(){
        this.mapNo = Global.data.MapNo;
        
        if(side == "left"){
            if(this.mapNo-1 < 0){
                Destroy(gameObject);
            }
            else 
            if(DB_Map.Entity(this.mapNo-1) != null){
                if(mapManager.MapMinX==0){
                    Destroy(gameObject);
                }
                else{
                    Vector3 pos = new Vector3(mapManager.MapMinX + 25,-60,0);
                    transform.position = pos;
                    this.mapNo -= 1;
                }
            }
            else{
                Destroy(gameObject);
            }
        }
        else if(side == "right"){
            if(DB_Map.Entity(this.mapNo+1) != null){
                if(mapManager.MapMaxX==0){
                    Destroy(gameObject);
                }
                else{
                    Vector3 pos = new Vector3(mapManager.MapMaxX - 25,-60,0);
                    transform.position = pos;
                    transform.Rotate(0,0,180);
                    this.mapNo += 1;
                }
                
            }
            else{
                Destroy(gameObject);
            }
        }
        else{
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Global.data.map[this.mapNo] != null){
            if(Global.data.map[this.mapNo].open){
                if(!this.open){
                    Color a = this.GetComponent<SpriteRenderer>().color;
                    a.a = 0.5f;
                    this.GetComponent<SpriteRenderer>().color = a;
                    this.open = true;
                }
            }
            else{
                if(this.open){
                    Color a = this.GetComponent<SpriteRenderer>().color;
                    a.a = 0f;
                    this.GetComponent<SpriteRenderer>().color = a;
                    this.open = false;
                }
            }
        }
        
        
        if(this.open){
            float now = Time.time * 1000;
            if(now - this.bounceTime >= 1500) {
                Color a = this.GetComponent<SpriteRenderer>().color;
                a.a = 0.5f;
                this.GetComponent<SpriteRenderer>().color = a;
                this.bounceTime = now;
            } else {
                float prog = (now - this.bounceTime) / 1500;

                prog = EasingFunctions.callName("easeOutElastic",0.5f,0.3f,prog);

                
                Color a = this.GetComponent<SpriteRenderer>().color;
                a.a = prog;
                this.GetComponent<SpriteRenderer>().color = a;

            }
        }
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(this.open){
            if (other.gameObject.tag == "Player"){
                if(Global.player.forcedMove){
                    var map = DB_Map.Entity(this.mapNo);
                    if(Global.data.map[map.no].open) {
                        MapRect mapRect = map.mapRect as MapRect;
                        
                        Global.loadWindow.open(()=>{
                            if(side == "left"){
                                Vector3 pos = Global.player.transform.position;
                                pos.x = mapRect.mapMaxX - Calc.mapSideSize;
                                Global.player.transform.position = pos;
                            }
                            else if(side == "right"){
                                Vector3 pos = Global.player.transform.position;
                                pos.x = mapRect.mapMinX + Calc.mapSideSize;
                                Global.player.transform.position = pos;
                            }

                            Global.pause = false;

                            if(map.no!=0)
                            {
                                GameObject sceneData = Instantiate(Global.obj.sceneData, new Vector3(0f,0f,0f), Quaternion.identity);
                                sceneData.GetComponent<SceneData>().mapNo = map.no;
                                sceneData.name = "SceneData";
                            }

                            SceneManager.LoadScene(map.scene);
                            Global.loadWindow.close(()=>{
                            });
                        });
                    }
                }
                
            }
        }
    }

}
