using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMachineCover : MonoBehaviour
{
    public delegate void func();
    public func callback;

    [SerializeField]
    private GameObject cover1,cover2,cover3;
    [SerializeField]
    private float time1,time2;

    private bool _open=true;
    private bool open=true;
    private float startTime = 0f;
    private bool ended=true;
    void Start()
    {
        cover1.GetComponent<SummonMachineCover_>().setTime(time1,time2);
        cover2.GetComponent<SummonMachineCover_>().setTime(time1,time2);
        cover3.GetComponent<SummonMachineCover_>().setTime(time1,time2);
    }

    // Update is called once per frame
    void Update()
    {
        if(!this.ended){
            float now = Time.time * 1000;
            if(now - this.startTime>= this.time1+this.time2){
                this.open = this._open;
                this.ended=true;
            }
        }
    }

    public void Open(){
        cover1.GetComponent<SummonMachineCover_>().Open();
        cover2.GetComponent<SummonMachineCover_>().Open();
        cover3.GetComponent<SummonMachineCover_>().Open();
        this.startTime = Time.time * 1000;
        this._open=true;
        this.ended=false;
    }
    public void Close(){
        cover1.GetComponent<SummonMachineCover_>().Close();
        cover2.GetComponent<SummonMachineCover_>().Close();
        cover3.GetComponent<SummonMachineCover_>().Close();
        this.startTime = Time.time * 1000;
        this._open=false;
        this.ended=false;
    }

    public bool isOpen(){
        return this.open;
    }
}
