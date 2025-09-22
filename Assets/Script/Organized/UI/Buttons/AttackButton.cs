using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AttackButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    [SerializeField]
    private Sprite defaultIcon;
    private int weaponNo;
    private Vector2 defaultSize;

    
    [SerializeField]
    private GameObject icon;

    private void Start()
    {
        base.Start();
        defaultSize = new Vector2(0.4f,0.4f);
    }
 
    void OnGUI(){
        base.OnGUI();

        if(weaponNo != Global.data.equip.weapon){

            weaponNo = Global.data.equip.weapon;
            if(weaponNo!=-1){
                var item = DB_Item.Entity(weaponNo);
                icon.GetComponent<Image>().sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
                icon.GetComponent<Image>().SetNativeSize();
                icon.GetComponent<RectTransform>().localScale = new Vector2(4f,4f);
            }
            else{

                icon.GetComponent<Image>().sprite = defaultIcon;
                icon.GetComponent<Image>().SetNativeSize();
                icon.GetComponent<RectTransform>().localScale = defaultSize;
            }
            
        }
    }

    
    public override void Execute()
    {
        Global.controller.SetPlayerAttack(this.toggleStatus);
    }
}
