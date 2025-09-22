using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapNotice : MonoBehaviour
{
    
    private float moveTime;
    private float startTime;
    private int step = 1;
    public string name;
    public GameObject image;
    public GameObject text;
    public bool localize = true;
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = new Vector3(1,0,1);
        this.startTime = Time.time * 1000;
        this.moveTime = Time.time * 1000;

        if(localize)
            this.text.GetComponent<Text>().text = Str.LocalizedStr("MapName",this.name);
        else
            this.text.GetComponent<Text>().text = this.name;
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time * 1000;
        float prog;
        switch(step){
            case 1:
                prog = (now-this.startTime)/300f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuart",0f,1f,prog);
                    transform.localScale = new Vector3(1,prog,1);
                }
                prog = (now-this.moveTime)/4000f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuad",0f,60f,prog);
                    transform.localPosition = new Vector3(0,250+prog,0);
                }
                else{
                    this.startTime = now;
                    step=2;
                }
            break;
            case 2:
                prog = (now-this.startTime)/300f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuart",1f,0f,prog);
                    transform.localScale = new Vector3(1,prog,1);
                }
                else
                {
                    Destroy(gameObject);
                }
            break;
        }
    }
}
