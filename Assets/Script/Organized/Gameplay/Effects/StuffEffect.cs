using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StuffEffect : MonoBehaviour
{
    [SerializeField]
    private GameObject img1,img2,img3;

    [SerializeField]
    private float speed = 1f;

    private float bounceTime = 0f;

    private void Start()
    {
       
        
    }

    public void SetColor(Color color){
        this.img1.GetComponent<Image>().color = color;
        this.img2.GetComponent<Image>().color = color;
        this.img3.GetComponent<Image>().color = color;
    }


    void FixedUpdate(){
        RectTransform rt1 = this.img1.GetComponent<RectTransform>();
        rt1.Rotate( new Vector3( 0, 0, 3*speed ) );
        RectTransform rt2 = this.img2.GetComponent<RectTransform>();
        rt2.Rotate( new Vector3( 0, 0, 2*speed ) );
        RectTransform rt3 = this.img3.GetComponent<RectTransform>();
        rt3.Rotate( new Vector3( 0, 0, -1*speed ) );


        float now = Time.time * 1000;
        if(now - this.bounceTime >= 1000) {
            transform.localScale = new Vector3(1.2f,1.2f,1.2f);
            this.bounceTime = now;
        } else {
            float prog = (now - this.bounceTime) / 1000;

            prog = EasingFunctions.callName("easeOutElastic",1.2f,1.0f,prog);

            transform.localScale = new Vector3(prog,prog,prog);
        }
        
    }

    
}
