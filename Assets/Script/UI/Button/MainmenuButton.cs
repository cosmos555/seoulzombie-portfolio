using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainmenuButton : ButtonAnimation
{
    [SerializeField]
    private string window;
    private ButtonAnimation buttonAnimation; 

    [SerializeField]
    private GameObject bulb;

    [SerializeField]
    private int expiration = 0;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();

        if(this.expiration>0){
            if(Global.data.wealth.daily<=this.expiration){
                if(!this.gameObject.activeSelf)
                    this.gameObject.SetActive(true);
            }
            else{ 
                if(this.gameObject.activeSelf)
                    this.gameObject.SetActive(false);
            }
        }
    }

    public void SetBulb(bool on){
        if(this.bulb!=null)
        {
            if(on){
                if(!this.bulb.activeSelf)
                    bulb.SetActive(true);
            }
            else{
                if(this.bulb.activeSelf)
                    bulb.SetActive(false);
            }
        }
        
    }

    public bool GetBulb(){
        if(this.bulb!=null)
        {
            return this.bulb.activeSelf;
        }
        return false;
    }

    public override void Execute()
    {
        Global.controller.WindowOnOff(this.window);
        SetBulb(false);
    }
}
