using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class Portrait : MonoBehaviour
{
    [SerializeField]
    private Equip equip;

    [SerializeField]
    private Equip equipSkin;

    [SerializeField]
    private Sprite empty,hairEmpty;

    [SerializeField]
    private GameObject[] maleBody, femaleBody;

    [System.Serializable]
    protected class StickDic : CustomDic.SerializableDictionary<string, Image>
    {

    }

    [SerializeField]
    private bool isFace = false;

    [SerializeField]
    protected StickDic list;

    void Start()
    {
        
        TakeOff();
        Refresh();
    }

  
    void OnGUI()
    {
        
    }
    void TakeOff(){
        for(int x=0;x<list.Count;x++){
            list.g_InspectorValues[x].sprite = empty;
        }
        list["hair"].sprite = hairEmpty;
    }
    void Refresh(){

        if(this.equip.gender==0){
            foreach(var b in this.maleBody) b.SetActive(true);
            foreach(var b in this.femaleBody) b.SetActive(false);
        }
        else if(this.equip.gender==1){
            foreach(var b in this.maleBody) b.SetActive(false);
            foreach(var b in this.femaleBody) b.SetActive(true);
        }


        if(!this.isFace){

        
            for(int i=0;i<this.equip.Count;i++)
            {
                if(this.equip[i]!=-1){
                    var item = DB_Item.Entity(this.equip[i]);
                    Idle1 idle1 = Global.data.idle1Data.idle1Row[item.no].idle1[this.equip.gender];
                    for(int x=0;x<idle1.stickType.Length;x++){
                        if(list.ContainsKey(idle1.stickType[x])){
                            list[idle1.stickType[x]].sprite = idle1.img[x];
                        }
                    }
                }
            }

                
            //         //Idle1 idle1 = Global.data.idle1Image[item.idle1];
                
        }

        
        //         //Idle1 idle1 = Global.data.idle1Image[skin.idle1];
            

        for(int i=0;i<this.equipSkin.Count;i++)
        {
            if(this.equipSkin[i]!=-1){
                var item = DB_Skin.Entity(this.equipSkin[i]);
                Idle1 idle1 = Global.data.idle1Data.idle1Row[item.no].idle1[this.equipSkin.gender];
                for(int x=0;x<idle1.stickType.Length;x++){
                    if(list.ContainsKey(idle1.stickType[x])){
                        list[idle1.stickType[x]].sprite = idle1.img[x];
                    }
                }
            }
        }
        
    }

    public void Set(Equip equip,Equip equipSkin){
        this.equip = equip;
        this.equipSkin = equipSkin;
        TakeOff();
        Refresh();
    }


}
