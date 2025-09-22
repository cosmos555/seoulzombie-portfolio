using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class SmallNotice : MonoBehaviour
{
    public string content;
    public bool directly = false;
    
    [SerializeField]
    public LocalizeStringEvent text;
    [SerializeField]
    private TMPro.TextMeshProUGUI dText;
    public IList<object> value;

    private float moveTime;
    private float startTime;
    private int step = 1;
    private float y = 65f;

    private string poolName;

    // Start is called before the first frame update
    void Start()
    {
        
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Init(){
        transform.localScale = new Vector3(1,0,1);
        this.startTime = Time.time * 1000;
        this.moveTime = Time.time * 1000;

        this.step=1;
        this.y = 65f;
        
        
        if(!directly){
            text.StringReference.Arguments = value;
            text.StringReference.SetReference("UI_String", this.content);
            text.RefreshString();
        }
        else{
            dText.text = content;
        }
    }

    public void Up(){
        this.y+=65;
        this.moveTime = Time.time * 1000;
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time * 1000;
        float prog;
        switch(step){
            case 1:
                prog = (now-this.startTime)/200f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuart",0f,1f,prog);
                    transform.localScale = new Vector3(1,prog,1);
                }
                prog = (now-this.startTime)/2000f;
                if(prog<=1f){
                }
                else{
                    this.startTime = now;
                    step=2;
                }
            break;
            case 2:
                prog = (now-this.startTime)/200f;
                if(prog<=1f){
                    prog = EasingFunctions.callName("easeOutQuart",1f,0f,prog);
                    transform.localScale = new Vector3(1,prog,1);
                }
                else
                {
                    if(poolName!="")
                        Global.poolManager.ReturnObject(poolName,gameObject);
                    else
                        Destroy(gameObject);
                }
            break;
        }
        prog = (now-this.moveTime)/2000f;
        if(prog<=1f){
            prog = EasingFunctions.callName("easeOutQuad",this.y-65,this.y,prog);
            transform.localPosition = new Vector3(0,-350+prog,0);
        }
    }
}
