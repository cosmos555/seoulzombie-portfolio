using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class SummonMachineText : MonoBehaviour
{
    [SerializeField]
    private GameObject text1,text2;

    private string _text;
    public string text;
    
    private float startTime = 0f;
    private bool ended = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if(text != _text){
            this.startTime = Time.time * 1000;
            this.ended = false;

            this.text2.GetComponent<LocalizeStringEvent>().StringReference.SetReference("UI_String", text);
            this.text2.GetComponent<LocalizeStringEvent>().RefreshString();

            this._text = text;
        }

        if(!this.ended){
            float now = Time.time * 1000;
            float prog = (now - this.startTime) / 1000f;    //1초

            prog = EasingFunctions.callName("easeOutBounce",0f,1.0f,prog);

            Vector3 pos1 = this.text1.transform.localPosition;
            pos1.y = 175f - 75f*prog;
            this.text1.transform.localPosition = pos1;

            Vector3 pos2 = this.text2.transform.localPosition;
            pos2.y = 250f - 75f*prog;
            this.text2.transform.localPosition = pos2;


            if(now > this.startTime+1000f)  //시간 초과
            {
                this.text1.GetComponent<LocalizeStringEvent>().StringReference.SetReference("UI_String", this._text);
                this.text1.GetComponent<LocalizeStringEvent>().RefreshString();

                pos1 = this.text1.transform.localPosition;
                pos1.y = 175f;
                this.text1.transform.localPosition = pos1;

                pos2 = this.text2.transform.localPosition;
                pos2.y = 250f;
                this.text2.transform.localPosition = pos2;

                
                this.ended = true;
            }
        }
    }
}
