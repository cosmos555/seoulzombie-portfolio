using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatWindow : MonoBehaviour
{

     bool active = true;

    [SerializeField]
    private TMPro.TextMeshProUGUI text;

    [SerializeField]
    private Transform chatRowParent;

    private List<ChatRow> chatRowList = new List<ChatRow>();
    
    private int chatMax = 20;
    private string[] chatList = new string[20];
    private int chatIndex = 0;


    // Start is called before the first frame update
    void Start()
    {
       
    }


    // Update is called once per frame
    void OnGUI()
    {
    }

    void OnEnable(){
        this.GetMyRank();
    }

    void GetMyRank(){
        if(Global.data.wealth.progress>0){
            Global.data.GetProgressAroundLeaderboad((leaderboard)=>{
                foreach (var entry in leaderboard)
                {
                    Global.data.myRank = entry.Position + 1;
                }
            },1);
        }
    }
    public void AddMessage(string msg){
        
        chatList[chatIndex] = msg;
        chatIndex++;
        if(chatIndex>=chatMax) chatIndex = 0;

        int index = chatIndex;
        string str = "";
        for(int i=0;i<chatMax;i++){
            if(chatList[index]!=null){
                str += "\n"+ chatList[index];
            }
            index++;
            if(index>=chatMax) index = 0;
        }


        text.text = str;


    }
    public void AddMessage(string[] msg){


        ChatRow chatrow = Global.poolManager.GetObject("ChatRow").GetComponent<ChatRow>();
        chatrow.transform.SetParent(chatRowParent);
        chatrow.transform.localScale = Vector3.one;
        chatrow.Set(msg);

        chatRowList.Add(chatrow);
        if(chatRowList.Count>chatMax){
            chatRowList[0].ReturnObject();
            chatRowList.RemoveAt(0);
        }

    }
    
    
}
