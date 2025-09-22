using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class Online : MonoBehaviour
{
    [SerializeField]
    private GameObject otherPlayerPrefab;

    private Dictionary<string, Player> dummyList = new Dictionary<string, Player>();
    public Dictionary<string, Player> DummyList{
        get{return dummyList;}
    }

    private Dictionary<string, int> dummyLifetimeList = new Dictionary<string, int>();

    private int dummyLifetime = 60;
    private int dummyMax = 30;

    [System.Serializable]
    private class OnlineData{
        public string name;
        public int level;
        public float x;
        public float y;
        public float z;
        public Equip equip;
        public Equip equipSkin;
    }

    private Vector2 lastPos = Vector2.zero;

    [SerializeField]
    private string channel = "town";

    private float secTick = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
        Global.online = this;
        //더미 소환

                
        //         //Calc.Log("test : "+entry.Profile.DisplayName);

                
        //         //otherPlayer.stat.mhp = 100;

        //         //otherPlayer.MoveTarget = new Vector2(1f,0f);
                
                
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time - secTick > 1f){
            
            if(Global.chat!=null){
                if(Global.chat.IsUnsubscribed(channel)){
                    if(lastPos.x != Global.player.transform.position.x || lastPos.y != Global.player.transform.position.y){
                        lastPos = Global.player.transform.position;
                        OnlineData onlineData = new OnlineData();
                        onlineData.name = Global.data.nickname;
                        onlineData.level = Global.data.level;
                        onlineData.x = Global.player.transform.position.x;
                        onlineData.y = Global.player.transform.position.y;
                        onlineData.z = Global.player.transform.position.z;
                        onlineData.equip = Global.data.equip;
                        onlineData.equipSkin = Global.data.equipSkin;
                        string json = JsonConvert.SerializeObject(onlineData);
                        
                        Global.chat.chatClient.PublishMessage(channel, json);
                    }
                }
                else{
                    if(Global.chat.Connected)
                        Global.chat.chatClient.Subscribe( new string[] { channel } , -1);
                }
            }

            
            var toRemove = new List<string>();
            foreach(var item in this.dummyList){
                this.dummyLifetimeList[item.Key] -= 1;
                if(this.dummyLifetimeList[item.Key] <= 0){
                    toRemove.Add(item.Key);
                    Destroy(this.dummyList[item.Key].gameObject);
                }
            }
            if(toRemove.Count > 0){
                for(int i=0;i<toRemove.Count;i++){
                    this.dummyList.Remove(toRemove[i]);
                    this.dummyLifetimeList.Remove(toRemove[i]);
                }
            }


            secTick = Time.time;
        }
    }

    public void SetOnlineData(string id, string data){
        if(id == Global.data.PlayfabCharId) return;
        
        if(this.dummyList.ContainsKey(id)){
            OnlineData onlineData = JsonConvert.DeserializeObject<OnlineData>(data);
            Player otherPlayer = dummyList[id];
            int i=0;
            bool isChange = false;
            for(i=0;i<otherPlayer.equip.Count;i++){
                if(otherPlayer.equip[i] != onlineData.equip[i]){
                    isChange = true;
                    break;
                }
            }
            if(!isChange){
                for(i=0;i<otherPlayer.equipSkin.Count;i++){
                    if(otherPlayer.equipSkin[i] != onlineData.equipSkin[i]){
                        isChange = true;
                        break;
                    }
                }
            }
            if(isChange){
                otherPlayer.SetEquip(onlineData.equip);
                otherPlayer.SetEquipSkin(onlineData.equipSkin);
                otherPlayer.RefEquip();
            }
            otherPlayer.Name = "LV" + onlineData.level + " " + onlineData.name;
            otherPlayer.MoveTarget = new Vector2(onlineData.x,onlineData.y);
            this.dummyLifetimeList[id] = dummyLifetime;
        }
        else{
            if(dummyList.Count > dummyMax) return;
            OnlineData onlineData = JsonConvert.DeserializeObject<OnlineData>(data);
            GameObject dummy = Instantiate(otherPlayerPrefab, new Vector3(onlineData.x,onlineData.y,onlineData.z), Quaternion.identity);
            Player otherPlayer = dummy.GetComponent<Player>();
            otherPlayer.SetEquip(onlineData.equip);
            otherPlayer.SetEquipSkin(onlineData.equipSkin);
            otherPlayer.RefEquip();
            otherPlayer.Name = "LV" + onlineData.level + " " + onlineData.name;
            this.dummyList.Add(id,otherPlayer);
            this.dummyLifetimeList.Add(id,dummyLifetime);
        }
    }
}
