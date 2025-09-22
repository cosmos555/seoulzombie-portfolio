using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;

public class PetInfoScreen : MonoBehaviour
{
    [SerializeField]
    private GameObject petButton,buttonScreen,purchaseButton,equipButton,rollButton,screen,inuseText,selectPetText;

    [SerializeField]
    private DiceStat diceStat;

    [SerializeField]
    private TMPro.TextMeshProUGUI priceText,explain;

    [SerializeField]
    private LocalizeStringEvent text;

    [SerializeField]
    private Image image;

    private List<PetRowButton> petRowButtonList = new List<PetRowButton>(); 

    void Start()
    {
        DB_Pet.ForEachEntity(
            entity => 
            {
                if(entity.open){
                    GameObject button = Instantiate(this.petButton,this.buttonScreen.transform);
                    
                    
                    PetRowButton petRowButton = button.GetComponent<PetRowButton>();
                    petRowButton.petNo = entity.no;
                    petRowButtonList.Add(petRowButton);

        
                    if(entity.no==0||Global.data.pet[entity.no].equip){
                        this.SetPet(entity.no);
                    }
                }
            }
        );
    }

    public void SetPet(int petNo){

        var pet = DB_Pet.Entity(petNo);
        if(pet!=null){
            string price = "";
            if(pet.priceType == "dia") price += "<sprite=0> ";
            if(pet.priceType == "mileage") price += "<sprite=22> ";
            
            price += pet.price.ToString("#,#0");

            purchaseButton.GetComponent<PetPurchaseButton>().petNo = petNo;
            equipButton.GetComponent<PetEquipButton>().petNo = petNo;

            priceText.text = price;

            image.sprite = pet.image;

            text.StringReference.SetReference("PetName", pet.name);
            text.RefreshString();

            if(Global.data.pet[petNo].purchase){
                purchaseButton.SetActive(false);
                rollButton.SetActive(true);
                
                if(Global.data.pet[petNo].equip){
                    inuseText.SetActive(true);
                    equipButton.SetActive(false);
                }else{
                    inuseText.SetActive(false);
                    equipButton.SetActive(true);
                }
            }
            else{
                purchaseButton.SetActive(true);
                equipButton.SetActive(false);
                rollButton.SetActive(false);
                inuseText.SetActive(false);
            }


            string explain = "["+Str.LocalizedStr("UI_String", "havingStat")+"]\n";
            var list = typeof(Stat).GetFields();
            foreach(var prop in list){
                string name = Str.LocalizedStr("UI_String", prop.Name);
        
                var val = pet.hStat.GetType().GetField(prop.Name).GetValue(pet.hStat);
                float isFloat = (float)System.Convert.ToDouble(val);
                int outI;
                string v;

                if(int.TryParse(val.ToString(),out outI))
                    v = ""+isFloat;    
                else
                    v = (isFloat * 100f) + "%";

                if(isFloat != 0f){
                    if(isFloat > 0f) explain += name + " : <color=green>+" + v + "</color>\n";
                    else explain += name + " : <color=red>+" + v + "</color>\n";
                }
            }
            this.explain.GetComponent<TMPro.TextMeshProUGUI>().text = explain;

            diceStat.SetStat(Global.data.pet[petNo].stat);

            
        }

        SetPetList();

        screen.SetActive(true);
        selectPetText.SetActive(false);
    }

    void SetPetList(){
        foreach(var petRowButton in petRowButtonList){
            petRowButton.Set();
        }
    }
  
    void OnGUI()
    {
       
        
    }

    public void SetLevel(int level){

                
    }

}
