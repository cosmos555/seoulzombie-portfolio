using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Podium : MonoBehaviour
{
    [SerializeField]
    private GameObject otherPlayerPrefab;

    // Start is called before the first frame update
    void Start()
    {
        int rank = 1;
        Global.data.GetProgressLeaderboard((leaderboard)=>{
            foreach (var entry in leaderboard)
            {
                if(entry.Profile.AvatarUrl == null) continue;
                string[] avatarUrl = entry.Profile.AvatarUrl.Split('_');
                Equip equip = JsonUtility.FromJson<Equip>(avatarUrl[0]);
                Equip equipSkin = new Equip();
                if(avatarUrl.Length > 1)
                    equipSkin = JsonUtility.FromJson<Equip>(avatarUrl[1]);

                string name = entry.Profile.DisplayName;
                
                GameObject dummy = Instantiate(otherPlayerPrefab, new Vector3(0f,0f,0f), Quaternion.identity,this.transform);
                
                dummy.transform.localScale = new Vector3(2f,2f,2f);
                OtherPlayer otherPlayer = dummy.GetComponent<OtherPlayer>();
                otherPlayer.SetEquip(equip);
                otherPlayer.SetEquipSkin(equipSkin);
                otherPlayer.RefEquip();
                otherPlayer.IsStuck = true;
                otherPlayer.GetComponent<Rigidbody2D>().isKinematic = true; 


                string grad = "";
                switch(rank){
                    case 1: 
                    dummy.transform.localPosition = new Vector3(0f,-1.18f,-300f);
                    grad = "<gradient=\"Gold\">";
                    break;
                    case 2: dummy.transform.localPosition = new Vector3(-0.96f,-0.66f,-300f);
                    grad = "<gradient=\"Silver\">";
                    break;
                    case 3: dummy.transform.localPosition = new Vector3(1.06f,-0.33f,-300f);
                    grad = "<gradient=\"Bronze\">";
                    break;
                }

                otherPlayer.NameText.color = new Color(1f,0.8f,0f,1f);

                string level = "LV1 ";
                foreach (var stat in entry.Profile.Statistics)
                {
                    if(stat.Name=="Level") 
                    {
                        level = "LV"+stat.Value.ToString()+" ";
                        break;
                    }
                    
                }
                otherPlayer.Name = grad+level+name+"</gradient>";

                rank++;
            }
            
        },3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
