using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ScreenButton : ButtonAnimation
{
    [SerializeField]
    private GameObject Screen;
    [SerializeField]
    private bool open = true;
    

    [SerializeField]
    private int level = 0;

    [SerializeField]
    private GameObject cover;

    private void Start()
    {
        base.Start();
        #if UNITY_IOS
            if(this.gameObject.name == "Coupon Button"){
                Destroy(this.gameObject);
            }
        #endif
    }
 
    void OnGUI(){
        base.OnGUI();
        if(cover != null){
            if(Global.data.level>=level){
                if(cover.activeSelf == true) cover.SetActive(false);
            }
            else{
                if(cover.activeSelf == false) cover.SetActive(true);
            }
        }
    }

    public override void Execute()
    {
        if(Global.data.level>=level){
            Screen.SetActive(open);
                        

        }
        else{
            Global.controller.SmallNotice("not_enough_level");
        }
        
        
    }
}
