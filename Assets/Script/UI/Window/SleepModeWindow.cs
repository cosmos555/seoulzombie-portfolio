using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class SleepModeWindow : MonoBehaviour ,IPointerDownHandler ,IPointerEnterHandler,IPointerExitHandler,IPointerUpHandler, IPointerClickHandler
{
    [SerializeField]
    private Text countDownText;

    private bool down = false;
    private float countDownTime = 0f;
   
    // Start is called before the first frame update
    void Start()
    {
        
        this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void OnGUI()
    {
        if(down){
            if(countDownTime != 0f){
                float now = Time.time;
                float time = 3f - (now - countDownTime);
                if(now - countDownTime > 3f){
                    Global.controller.SetSleepMode(false);
                    down = false;
                    countDownTime = 0f;
                    countDownText.text = "3.0";
                    if(Global.player != null)
                    {
                        Global.player.CallMinion();
                    }
                }
                else countDownText.text = time.ToString("0.0");
            }
            
        }
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {

    }
    public void OnPointerDown(PointerEventData eventData)
    {
        down = true;
        countDownTime = Time.time;
    }

 
    
    public void OnPointerEnter(PointerEventData eventData)
    {

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        down = false;
        countDownTime = 0f;
        countDownText.text = "3.0";
    }
    

}
