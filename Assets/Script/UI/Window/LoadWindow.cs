using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadWindow : MonoBehaviour
{
    public bool on = false;
    private bool _on = true;
    private bool ended = false;
    
    public GameObject window;
    private float windowTime;

    public delegate void func();
    public func callback;
    // Start is called before the first frame update
    void Start()
    {
        Global.loadWindow = GetComponent<LoadWindow>();
        callback = ()=>{};
    }
    public void open(func call){
        callback = call;
        this.on = true;
    }
    public void close(func call){
        callback = call;
        this.on = false;
    }
    void end(){
        if(!ended){
            ended=true;
            callback();
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        float now = Time.time * 1000;


        if(on != _on){
            this.windowTime=now;
            _on = on;
            ended = false;
        }

        if(_on){
            float prog = (now-this.windowTime)/600f;
            if(window.activeSelf==false) window.SetActive(true);
            if(prog<=1f){
                prog = EasingFunctions.callName("easeOutExpo",1440f,0f,prog);
                window.transform.localPosition = new Vector3(0,prog,0);
                
            } else {
                end();
            }
        }
        else{
            float prog = (now-this.windowTime)/600f;
            if(window.activeSelf==false) window.SetActive(true);
            if(prog<=1f){
                prog = EasingFunctions.callName("easeOutExpo",0f,-1440f,prog);
                window.transform.localPosition = new Vector3(0,prog,0);
                
            } else {
                end();
            }
        }
    }
}
