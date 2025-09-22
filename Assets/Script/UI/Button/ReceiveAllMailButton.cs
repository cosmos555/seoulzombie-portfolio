using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ReceiveAllMailButton : ButtonAnimation
{
    
    [SerializeField]
    private MailWindow window;
    
    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
       
        window.ReceiveAll();
    }
}
