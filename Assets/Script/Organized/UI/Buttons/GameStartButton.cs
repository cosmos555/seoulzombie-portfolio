using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameStartButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    private GameObject controller;
    private GameObject gameUI;
    private void Start()
    {
        base.Start();
        gameUI = Global.controller.gameObject;
        gameUI.SetActive(false);
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    

    public override void Execute()
    {
        Global.data.GetData();
        gameUI.SetActive(true);
        SceneManager.LoadScene("Town");
        
    }
}
