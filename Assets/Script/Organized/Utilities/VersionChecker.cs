using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class VersionChecker : MonoBehaviour
{
    [SerializeField]
    private LoadSceneManager loadSceneManager;  

    
    [SerializeField]
    private NoticePopupInLoad noticePopup; 

    public class ServerStatus{
        public string version;
        public int open;
        public int test;
    }

    void Start()
    {
        //버전코드 파싱
        string[] localVersion = Application.version.Split('.');
        Global.major = int.Parse(localVersion[0]);
        Global.minor = int.Parse(localVersion[1]);
        Global.hotfix = int.Parse(localVersion[2]);


        #if UNITY_EDITOR
            StartCoroutine(DataGet());
        #elif UNITY_ANDROID
            StartCoroutine(DataGet());
        #elif UNITY_IOS
            StartCoroutine(DataGet());
        #endif
        
    }


    //     //byte[] bytes = System.Text.Encoding.ASCII.GetBytes(b);

    //         //UploadHandlerRaw uH = new UploadHandlerRaw(bytes);


    //         else

    IEnumerator DataGet(){
        UnityWebRequest request = UnityWebRequest.Get(Global.statusURL);
        DownloadHandlerBuffer dH = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = dH;
        yield return request.SendWebRequest();

        if(request.error != null){
            this.noticePopup.Appear();
            this.noticePopup.Set("Let us know this error\n"+request.error,true,true);
        }
        else if (request.isNetworkError)
        {
            this.noticePopup.Appear();
            this.noticePopup.Set("Let us know this network error\n"+request.isNetworkError,true,true);
        }
        else if (request.isHttpError)
        {
            this.noticePopup.Appear();
            this.noticePopup.Set("Let us know this http error\n"+request.isNetworkError,true,true);
        }
        else{
            ServerStatus serverStatus = JsonUtility.FromJson<ServerStatus>(request.downloadHandler.text);
            //버전 체크 강제로
            GameStart(serverStatus);
            //버전 강제로
        }
    }
    void GameForcedStart(ServerStatus serverStatus){
        if(serverStatus.test == 2) {
            this.loadSceneManager.LoadStart();
        }
        else{
            this.noticePopup.Appear();
            this.noticePopup.Set("notice_server_end",true);
        }
    }
    void GameStart(ServerStatus serverStatus){
        if(serverStatus.open == 1) {

            string[] version = serverStatus.version.Split('.');
            int major = int.Parse(version[0]);
            int minor = int.Parse(version[1]);
            int hotfix = int.Parse(version[2]);
            

            if(Global.major < major || Global.minor < minor) {
                this.noticePopup.Appear();
                this.noticePopup.Set("old_version",true,false,true);
            }
            else 
            {
                if(Global.hotfix < hotfix){
                
                    this.noticePopup.Appear();
                    this.noticePopup.Set("old_version2",true,false,true,true);
                    this.noticePopup.callback = ()=>{
                        loadSceneManager.LoadStart();
                    };
                }
                else{
                    loadSceneManager.LoadStart();
                }
                

            }
    
            
        }
        else{
            this.noticePopup.Appear();
            this.noticePopup.Set("notice_server_end",true);
        }
    }

  
}
