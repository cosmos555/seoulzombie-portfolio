using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Json;

public class RankRow : MonoBehaviour
{
    private PlayerLeaderboardEntry entry;
    public PlayerLeaderboardEntry Entry{
        get{
            return entry;
        }
        set{
            entry = value;
            Refresh();
        }
    }

    public bool myRank = false;

    [SerializeField]
    private GameObject myRankObject;

    [SerializeField]
    private Text rank,name,level,mapName;

    [SerializeField]
    private Portrait portrait;
    // Start is called before the first frame update
    void Start()
    {
        if(myRank){
            myRankObject.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Refresh(){
        rank.text = (entry.Position + 1).ToString();
        if(entry.Profile.AvatarUrl != null){
            string[] avatarUrl = entry.Profile.AvatarUrl.Split('_');
            string equip = avatarUrl[0];
            string equipSkin = JsonUtility.ToJson(new Equip());
            if(avatarUrl.Length > 1)
                equipSkin = avatarUrl[1];

            portrait.Set(JsonUtility.FromJson<Equip>(equip),JsonUtility.FromJson<Equip>(equipSkin));
        }
        

        name.text = entry.Profile.DisplayName;
        foreach (var stat in entry.Profile.Statistics)
        {
            if(stat.Name=="Level") level.text = "LV. "+stat.Value.ToString();
            if(stat.Name=="Progress") {
                DB_Map map = DB_Map.Entity(stat.Value);
                DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
                
                mapName.text = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);
                
            }
            
        }
    }
}
