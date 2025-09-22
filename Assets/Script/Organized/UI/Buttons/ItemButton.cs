using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    public GameObject icon;
    public GameObject type;
    public GameObject level;
    public GameObject star;

    public GameObject popup;

    public int itemNo;
    private void Start()
    {
        base.Start();

        var item = DB_Item.Entity(this.itemNo);
        if(item != null){
            
            var image = this.icon.GetComponent<Image>();
            image.sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];

            string sType = Str.ItemTypeString(item.type);
            this.type.GetComponent<Text>().text = sType;

            for(int x=0;x<item.grade;x++){
                GameObject g = Instantiate(star, this.transform.position, Quaternion.identity);
                float posx = ((float)x*28)-(Mathf.Floor((float)item.grade/2f))*28 + (14*((item.grade+1)%2));


                g.transform.parent = this.transform;
                g.transform.localScale = new Vector3(1f,1f,1f);
                g.GetComponent<RectTransform>().anchoredPosition  = new Vector3(posx,0f,0f);
                g.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,1f);
                g.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,1f);

                g.GetComponent<Image>().color = Calc.GradeColor(item.grade);

                this.GetComponent<Image>().color = Calc.GradeColor(item.grade,true);
            }
        }
        
    }
 
    void OnGUI()
    {
        base.OnGUI();
        
    }

    
    public override void Execute()
    {
        GameObject p = Instantiate(this.popup, new Vector3(0f,0f,0f), Quaternion.identity, Global.controller.transform);
        p.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
        p.GetComponent<ItemPopup>().itemNo = this.itemNo;
    }
}
