using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class DiaTap : TapScreen
{

    [SerializeField]
    private GameObject product1,product2,banner;
  
    void Start()
    {

    }
  
    void OnGUI()
    {
        if(Global.data.option.diaCount == 0){
            if(!banner.activeSelf){
                product1.SetActive(false);
                product2.SetActive(true);
                banner.SetActive(true);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform);
            }
        }
        else{
            if(banner.activeSelf){
                product1.SetActive(true);
                product2.SetActive(false);
                banner.SetActive(false);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform);
            }
        }
    }

}