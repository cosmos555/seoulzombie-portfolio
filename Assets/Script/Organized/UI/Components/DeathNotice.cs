using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeathNotice : MonoBehaviour
{
    
    private float moveTime;
    private float startTime;
    private float hitTime;
    private int step = 0;
    [SerializeField]
    private Image background;
    [SerializeField]
    private GameObject image,homeButton;
    [SerializeField]
    private RevivalButton beforeButton;
    
    private Color color;
    // Start is called before the first frame update
    void Start()
    {
        this.reset();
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
                    this.image.transform.localScale = new Vector3(prog,1,1);
                }
                prog = (now-this.moveTime)/4000f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuad",0f,60f,prog);
                    this.image.transform.localPosition = new Vector3(0,250+prog,0);
                }
                else{
                }
            break;
            default:
                prog = (now-this.hitTime)/200f;
                if(prog>1f) prog = 1f;
                color.a = 1f - prog;
                this.background.color = color;
            break;
        }
    }
    public void hit(){
        color.a = 1f;
        this.background.color = color;
        this.hitTime = Time.time * 1000;
    }
    public void go(){
        if(step == 0){
            this.startTime = Time.time * 1000;
            this.moveTime = Time.time * 1000;
            step=1;
            this.image.SetActive(true);
            this.homeButton.SetActive(true);
            this.beforeButton.gameObject.SetActive(true);
            this.beforeButton.AutoExecute();
            color.a = 1f;
            this.background.color = color;
        }
        
    }
    public void reset(){
        float now = Time.time * 1000;
        this.startTime = now;
        this.moveTime = now;
        this.hitTime = now;
        this.image.SetActive(false);
        this.homeButton.SetActive(false);
        this.beforeButton.gameObject.SetActive(false);

        this.step = 0;

        color = this.background.color;
    }
}
