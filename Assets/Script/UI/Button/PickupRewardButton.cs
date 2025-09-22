using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class PickupRewardButton : ButtonAnimation
{
    [SerializeField]
    private SummonWindow window;

    private void Start()
    {
        base.Start();

    }
 
    void OnGUI(){
        base.OnGUI();
       
    }

   

    public override void Execute()
    {
        if(this.window.PickupCall()){
            List<Stuff> list = new List<Stuff>();

            Stuff stuff = new Stuff();   

            List<int> activeList = window.PickupDC.list;

            int activeNo = activeList[Random.Range(0,activeList.Count)];

            stuff = new Stuff();   
            stuff.type = "active";
            stuff.value = activeNo;
            stuff.count = 1;
            list.Add(stuff);
            Global.data.active[activeNo].count+=1;
           
            Global.data.PlayerSetWealth(79,0);

            Global.data.SaveDicAdd("wealth");
            Global.data.SaveDicAdd("active",true);

            GameObject popup = Instantiate(Global.controller.LightRewardP, Global.controller.transform);
            popup.GetComponent<LightRewardPopup>().Rewards = list;
            
            Global.soundManager.Play("ClickSpecial");
        }
        
    }
}
