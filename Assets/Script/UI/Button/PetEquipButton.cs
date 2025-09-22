using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PetEquipButton : ButtonAnimation
{
    public int petNo = 0;
    
    [SerializeField]
    public PetInfoScreen petInfoScreen;
   
    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        if(Global.data.pet[petNo].purchase){
            for(int i=0;i<Global.data.pet.Count;i++){
                Global.data.pet[i].equip = false;
            }
            Global.data.pet[petNo].equip = true;

            var pet = DB_Pet.Entity(petNo);
            GameObject petObject = Instantiate(pet.prefab, Global.player.transform.position, Quaternion.identity);
            petObject.GetComponent<Minion>().Owner = Global.player.gameObject;

            
            petInfoScreen.SetPet(petNo);
        }
        
    }

    public override void ExecuteEnd(){
        Global.data.SaveDicAdd("pet",true);
        Global.data.CalcAddedStat();
    }
}
