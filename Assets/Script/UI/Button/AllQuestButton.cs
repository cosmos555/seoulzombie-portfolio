using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AllQuestButton : ButtonAnimation
{
  
    [SerializeField]
    private QuestWindow window;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
    }


    public override void Execute()
    {
        this.window.AcquireAllQuest();
        Global.controller.SetBulb("Quest",false);
    }

    public override void ExecuteEnd(){
        
    }
}
