using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;
using UnityEngine.Networking;

public class Connection : MonoBehaviour
{
    private float minTick = 0f;

    private string ticket = "";

    public bool on = true;

    public class ServerStatus{
        public string version;
        public int open;
    }
 
    // Start is called before the first frame update
    void Start()
    {
        Global.connection = this;
    }

    // Update is called once per frame
    void Update()
    {
        if(on){
            if(minTick != 0f){//시작된 경우
                if(Time.time - minTick > 60f){//분당 1회
                    StartCoroutine(DataGet());
                    this.CheckLoginTicket();
                    minTick = Time.time;
                }
            }
            else{
                if(Global.data != null){
                    if(Global.data.dataLoaded){
                        minTick = Time.time;
                        this.SetLoginTicket();
                    }
                }
            }
        }

        
    }

    IEnumerator DataGet(){
        UnityWebRequest request = UnityWebRequest.Get(Global.statusURL);
        DownloadHandlerBuffer dH = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = dH;
        yield return request.SendWebRequest();

        if(request.error == null){
            ServerStatus serverStatus = JsonUtility.FromJson<ServerStatus>(request.downloadHandler.text);
            CheckLogin(serverStatus);
        }
        else{
        }
    }

        
    //         //this.LostConnection();

    void CheckLogin(ServerStatus serverStatus){
        if(serverStatus.open == 1) {

            string[] version = serverStatus.version.Split('.');
            int major = int.Parse(version[0]);
            int minor = int.Parse(version[1]);
            int hotfix = int.Parse(version[2]);
            

            if(Global.major < major) {
                this.LostConnection("old_version");
            }
    
        }
        else{
            this.LostConnection("connection_lost");
        }
    }

    void CheckLoginTicket(){
        var request = new GetUserDataRequest { PlayFabId = Global.data.PlayfabCharId,Keys = new List<string> { "Ticket" }};
        PlayFabClientAPI.GetUserData(request, (result)=>{
            if(result.Data["Ticket"].Value != ticket){
                this.LostConnection("other_login");
            }
           
        }, (error)=>{
        });
    }

    void LostConnection(string reason = "connection_lost"){
        Global.controller.NoticeAndExit(reason);
        Global.data.SaveDicAddAll(true);
    }

    void SetLoginTicket(){
        this.ticket = Random.Range(0,1000000000).ToString();

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("Ticket", ticket);

        var request = new UpdateUserDataRequest {Data = data,Permission = UserDataPermission.Private};
        PlayFabClientAPI.UpdateUserData(request, (result)=>{

        }, (error)=>{

        });
    }
}
