using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PetPurchaseButton : ButtonAnimation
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
        var pet = DB_Pet.Entity(petNo);
        if(pet!=null){
            int wealth = (int)System.Convert.ToInt32(new Wealth().GetType().GetField(pet.priceType).GetValue(Global.data.wealth));
            if(wealth>=pet.price){
                if(pet.priceType=="dia")
                    Global.data.PlayerGetWealth(2,-pet.price);
                if(pet.priceType=="mileage")
                    Global.data.PlayerGetWealth(6,-pet.price);
            

                Global.data.pet[petNo].purchase = true;
                petInfoScreen.SetPet(petNo);
                Global.soundManager.Play("ClickSpecial");
            }
            else{
                Global.controller.SmallNotice("not_enough_"+pet.priceType);
                Global.soundManager.Play("ClickFailed");
            }
        }
        
    }

    public override void ExecuteEnd(){
        
        Global.data.SaveDicAdd("wealth",true);
        Global.data.SaveDicAdd("pet",true);
        Global.data.CalcAddedStat();
    }
}
