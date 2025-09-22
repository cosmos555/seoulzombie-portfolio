using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatRow : MonoBehaviour
{
    [SerializeField]
    private Portrait face;
    [SerializeField]
    private TMPro.TextMeshProUGUI content,name;

    private string poolName = "";
    // Start is called before the first frame update
    void Start()
    {
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Set(string[] msg){
        Equip equip = new Equip();
        if(msg.Length>3){
            equip = JsonUtility.FromJson<Equip>(msg[3]);
            
        }
        if(msg.Length>2){  
            face.Set(equip,equip);
            name.text = msg[0] + "(" + msg[1] + "" + Str.LocalizedStr("UI_String","nrank") + ")";
            content.text = msg[2];
        }
        else{

        }
        
    }

    public void ReturnObject(){
        if(poolName != "") Global.poolManager.ReturnObject(poolName,gameObject);
        else Destroy(gameObject);
    }

}
