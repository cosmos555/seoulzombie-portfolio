using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HotTime : MonoBehaviour
{
    private float tick = 0f;


    [SerializeField]
    private Text text;

    [SerializeField]
    private Image image;

    private bool on = false;
    private bool first = false;


    // Start is called before the first frame update
    void Start()
    {
      
    }



    // Update is called once per frame
    void Update()
    {
        float now = Time.time;
        if(now-tick>1f){
            tick = now;
            if(Global.data.IsHotTime()){
                if(!on || !first){
                    on = true;
                    first = true;
                    image.color = new Color(1f,0f,0f,1f);
                    text.color = new Color(1f,0f,0f,1f);
                }
                transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.8f,0,0f);
            }
            else{
                if(on || !first){
                    on = false;
                    first = true;
                    image.color = new Color(0.5f,0.5f,0.5f,1f);
                    text.color = new Color(0.5f,0.5f,0.5f,1f);
                }
            }
        }
    }

}
