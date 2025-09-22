using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipBox : MonoBehaviour
{
    public int itemNo = -1;
    public GameObject image;
    public string type;
    // Start is called before the first frame update
    void Start()
    {
        
    
    }

    // Update is called once per frame
    void Update()
    {
        var e = Global.data.equip.GetType().GetField(this.type);
        int equipNo = (int)e.GetValue(Global.data.equip);

        if(this.itemNo != equipNo){
            this.itemNo = equipNo;

            if(equipNo!=-1)
            {
                DB_Item item = DB_Item.Entity(equipNo);
                Sprite icon = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];    
                Image img = this.image.GetComponent<Image>();
                img.sprite = icon;
            }
            else{
                Image img = this.image.GetComponent<Image>();
            }
        }
    }
}
