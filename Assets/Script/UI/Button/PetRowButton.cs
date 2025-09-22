using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class PetRowButton : ButtonAnimation
{
    
    public int petNo = 1;
    [SerializeField]
    private LocalizeStringEvent text,status;
    [SerializeField]
    private Image image;


    private void Start()
    {
        base.Start();

        var pet = DB_Pet.Entity(petNo);
        if(pet!=null){
            if(pet.open){
                text.StringReference.SetReference("PetName", pet.name);
                text.RefreshString();
                image.sprite = pet.image;
            }
            else Destroy(gameObject);
        }
        else Destroy(gameObject);
        Set();
        //튜토리얼코드
    }

    public void Set(){
        if(Global.data.pet[petNo].purchase){
            if(Global.data.pet[petNo].equip){
                status.StringReference.SetReference("UI_String", "insummon_purple");
                status.RefreshString();
            }
            else{
                status.StringReference.SetReference("UI_String", "haveon_green");
                status.RefreshString();
            }
        }
        else{
            status.StringReference.SetReference("UI_String", "nothave_red");
            status.RefreshString();
        }
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        GameObject.Find("PetInfoScreen").GetComponent<PetInfoScreen>().SetPet(petNo);
        Global.data.SaveDicAdd("pet",true);
    }
}
