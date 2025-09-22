using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMachineCover_ : MonoBehaviour
{

    [SerializeField]
    private GameObject cover1,cover2;

    private int phase = 1;
    
    private bool _open = true,ended = true;
    private bool open = true;

    private float time1 = 500f;
    private float time2 = 500f;
    
    private float startTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        Vector3 pos1 = this.cover1.transform.localPosition;
        pos1.y = 70;
        this.cover1.transform.localPosition = pos1;

        Vector3 pos2 = this.cover2.transform.localPosition;
        pos2.y = 150;
        this.cover2.transform.localPosition = pos2;
        
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time * 1000;
        if(!this.ended)
        {
            if(this._open){

                float prog = 0f;
                
                if(phase == 1) prog = (now - this.startTime) / this.time1;
                else if(phase == 2) prog = (now - this.startTime) / this.time1;

                if(prog>1){
                    if(phase==1){
                        phase=2;
                        this.startTime = now;
                    }
                    else if(phase==2){
                        phase=1;
                        this.open = true;
                        this.ended = true;
                    }
                }
                else{
                    prog = EasingFunctions.callName("easeOutBounce",0f,1.0f,prog);
                
                    if(phase==1){
                        Vector3 pos1 = this.cover1.transform.localPosition;
                        pos1.y = 70f*prog;
                        this.cover1.transform.localPosition = pos1;

                        Vector3 pos2 = this.cover2.transform.localPosition;
                        pos2.y = 70f*prog;
                        this.cover2.transform.localPosition = pos2;
                    }
                    else if(phase==2){
                        Vector3 pos2 = this.cover2.transform.localPosition;
                        pos2.y = 70f+80f*prog;
                        this.cover2.transform.localPosition = pos2;
                    }
                }
            }
            else {
                float prog = 0f;
                
                if(phase == 1) prog = (now - this.startTime) / this.time1;
                else if(phase == 2) prog = (now - this.startTime) / this.time1;

                if(prog>1){
                    if(phase==1){
                        phase=2;
                        this.startTime = now;
                    }
                    else if(phase==2){
                        phase=1;
                        this.open = false;
                        this.ended = true;
                    }
                }
                else{
                    prog = EasingFunctions.callName("easeOutBounce",0f,1.0f,prog);
                
                    if(phase==1){
                        
                        Vector3 pos1 = this.cover1.transform.localPosition;
                        pos1.y = 70f - 70f*prog;
                        this.cover1.transform.localPosition = pos1;

                        Vector3 pos2 = this.cover2.transform.localPosition;
                        pos2.y = 150f - 80f*prog;
                        this.cover2.transform.localPosition = pos2;
                    }
                    else if(phase==2){

                        Vector3 pos2 = this.cover2.transform.localPosition;
                        pos2.y = 70f - 70f*prog;
                        this.cover2.transform.localPosition = pos2;
                    }
                }
            }
        }
        
    }
    public void setTime(float t1,float t2){
        this.time1 = t1;
        this.time2 = t2;
    }
    public void Open(){
        this._open = true;
        this.ended = false;
        this.startTime = Time.time * 1000;
    }
    public void Close(){
        this._open = false;
        this.ended = false;
        this.startTime = Time.time * 1000;
    }

    public bool isOpen(){
        return this.open;
    }
}
