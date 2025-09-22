using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MissionTimer : MonoBehaviour
{
    [SerializeField]
    private int time;
    
    private bool ended=false,start=false;
    private float startTime;

    [SerializeField]
    private Text text;

    public bool Ended{
        get{
            return ended;
        }
    }

    private void Start()
    {
       
    }

    public void TimerOn(int sec){
        start = true;
        ended = false;
        time = sec;
        startTime = Time.time;
    }

    public void TimerOff(){
        start=false;
        ended = false;
    }
 
    void OnGUI(){
        if(!Global.pause){
            if(start&&!ended){
                float now = Time.time;
                float remain = time - (now-startTime);
                string tt = "";
                if(remain>0){
                    int min = Mathf.FloorToInt(remain/60);
                    int sec = Mathf.FloorToInt(remain)%60;
                    int ms = Mathf.FloorToInt((remain-Mathf.FloorToInt(remain))*100);
                    tt = min.ToString("00")+":"+sec.ToString("00")+":"+ms.ToString("00");
                }
                else{
                    ended=true;
                    tt = "00:00:00";
                }
                text.text = tt;
            }
        }
        
    }

}
