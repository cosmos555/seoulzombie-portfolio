using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMachine : MonoBehaviour
{
    public delegate void func();
    public func callback;


    [SerializeField]
    private GameObject cover,gear,gauge,window,spark,body;

    private SummonWindow _window;
    private SummonMachineCover _cover;
    private SummonMachineGear _gear;
    private RectTransform _gauge;

    public float shake = 0f;

    private float startTime = 0f;
    private bool ended = true;
    private int phase = 0;
    
    [SerializeField]
    private float aniTime = 5000f;
    // Start is called before the first frame update
    void Start()
    {
        this._window = window.GetComponent<SummonWindow>();
        this._cover = cover.GetComponent<SummonMachineCover>();
        this._gear = gear.GetComponent<SummonMachineGear>();
        this._gauge = gauge.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

        if(!this.ended){
            float now = Time.time * 1000;

            if(phase==1){
                if(now - this.startTime >= 1000f){
                    phase=2;
                    startTime = Time.time * 1000;
                    this.spark.GetComponent<Animator>().SetTrigger("start");
                    
                    
                    Global.soundManager.Play("Summoning");
                }

            }
            else if(phase==2){
                

                if(now - this.startTime >= aniTime){
                    phase=3;
                    startTime = Time.time * 1000;
                    this.spark.GetComponent<Animator>().SetTrigger("start");
                }
                else{
                    shake = (now - this.startTime)/aniTime;
                    float prog = EasingFunctions.callName("easeInBounce",0f,1.0f,shake);
                    _gauge.sizeDelta = new Vector2(134*prog,20);
                }
            }
            else if(phase == 3){
                if(now - this.startTime >= 1000f){
                    this.ended = true;
                    shake=0f;
                    Vector3 pos = body.transform.localPosition;
                    pos.x = 0;
                    pos.y = 0; 
                    body.transform.localPosition = pos;
                    this._cover.Open();
                    Global.soundManager.Play("MachineOpen");
                    this._gear.spin = false;
                    _gauge.sizeDelta = new Vector2(0,20);
                    this.phase = 0;
                    callback();
                }
            }

            
            if(shake != 0f){
                Vector3 pos = body.transform.localPosition;
                pos.x = Time.deltaTime * Random.Range(-shake*1000,shake*1000);
                pos.y = Time.deltaTime * Random.Range(-shake*1000,shake*1000); 
                body.transform.localPosition = pos;
            }
        }
    }

    public void start(func call) {
        startTime = Time.time * 1000;
        this._cover.Close();
        this._gear.spin = true;
        this.ended = false;
        this.phase = 1;
        this.spark.GetComponent<Animator>().SetTrigger("start");
        
        Global.soundManager.Play("MachineClose");

        callback = call;
    }
}
