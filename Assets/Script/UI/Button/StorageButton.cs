using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class StorageButton : ButtonAnimation
{
    [SerializeField]
    private GameObject Screen;

    [SerializeField]
    private GameObject bulb;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
            
            
        //         case 1:
        //         case 2:
        //         case 3:
        //         case 4:
            

        if(!this.bulb.activeSelf){
            if(Global.data.wealth.dropBox1>0 || Global.data.wealth.dropBox2>0 || Global.data.wealth.dropBox3>0 ||Global.data.wealth.dropBox4>0){
                this.bulb.SetActive(true);
            }
        }
        else{
            if(Global.data.wealth.dropBox1<=0 && Global.data.wealth.dropBox2<=0 && Global.data.wealth.dropBox3<=0 && Global.data.wealth.dropBox4<=0){
                this.bulb.SetActive(false);
            }
        }
    }

    public override void Execute()
    {
        
        Screen.SetActive(true);
        
        
    }
}
