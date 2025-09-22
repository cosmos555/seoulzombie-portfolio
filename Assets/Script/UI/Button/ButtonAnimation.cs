using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonAnimation : MonoBehaviour ,IPointerDownHandler ,IPointerEnterHandler,IPointerExitHandler,IPointerUpHandler, IPointerClickHandler
{
    public string easingFunction = "easeOutElastic";
    public string eventName = "";
    public int animationTime = 600;
    public bool toggle = false;
    public bool toggleStatus = false;
    public float onAlpha = 1f;
    public float offAlpha = 0.6f;
    public bool pushAndHold = false;
    
    private bool push = false;
    private float animationStartTime = 0f;
    private float pushStartTime = 0f;
    private float holdStartTime = 0f;
    [SerializeField]
    protected float buttonSize = 1.0f;
    [SerializeField]
    protected string soundName = "Click";
    private bool drag = false;

    [SerializeField]
    private bool autoExecute = false;

    [SerializeField]
    private string playerpref = ""; //토글일 경우만 사용

    [SerializeField]
    private string[] saveList;

    [SerializeField]
    private GameObject toggleSpin,levelLock = null;
    private float spinAngle = 0f;

    [SerializeField]
    private int lockLevel = 0;
   
    
    [SerializeField]
    protected float autoExecuteTime = 10f;

    protected float autoTime = 0f;
    
    public FingerPointer fingerPointer = null;

    private bool tutorial = false;
    [SerializeField]
    protected int tutorialNo = 0;
    public int TutorialNo{
        get{
            return tutorialNo;
        }
        set{
            tutorialNo = value;
        }
    }
    
    [SerializeField]
    private RectTransform bar;
    [SerializeField]
    private float barWidth = 550f,barHeightMargin = 0f;

    [SerializeField]
    protected Image buttonImage;
    public Image ButtonImage{
        get{
            return buttonImage;
        }
    }

    private Color buttonColor;
    private Color buttonClickedColor;

    [SerializeField]
    protected bool animation = true;

    protected void Start()
    {
        if(this.buttonImage != null)
        {
            this.buttonColor = this.buttonImage.color;
            this.buttonClickedColor = new Color(this.buttonColor.r,this.buttonColor.g,this.buttonColor.b,0.6f);
        }
        
       if(this.toggle){
            // buttonImage를 이용하십시오
            float size = this.buttonSize;
            if(this.toggleStatus){
                size*=0.95f;
                if(this.buttonImage != null)
                    this.buttonImage.color = this.buttonColor;
            }
            else {
                if(this.buttonImage != null)
                    this.buttonImage.color = this.buttonClickedColor;
            }
            transform.localScale = new Vector3(size,size,size);

            if(this.playerpref.Length>0){
                if(PlayerPrefs.GetInt(this.playerpref,0)==1){
                    this.toggleStatus = true;
                    
                    this.Animation(true);
                    this.push = false;
                }
                else{
                    this.toggleStatus = false;
                }
            }
        }

        if(this.autoExecute){
            this.autoTime = Time.time;
        }

    }

    public void SetColorOn(bool isOn){
        if(this.buttonImage){
            if(isOn){
                this.buttonImage.color = this.buttonColor;
            }
            else {
                this.buttonImage.color = this.buttonClickedColor;
            }
        }
    }
 
    protected void OnGUI(){
        
        if(this.lockLevel!=0){
            if(this.lockLevel<=Global.data.level){
                if(this.levelLock!=null) {
                    if(this.levelLock.activeSelf) this.levelLock.SetActive(false);
                }
            }
            else{
                if(this.levelLock!=null) {
                    if(!this.levelLock.activeSelf) this.levelLock.SetActive(true);
                }
            }
        }

        if(this.animation){
            if(this.animationStartTime!=0f){
                var now = Time.time * 1000;
                var prog = (now - this.animationStartTime) / this.animationTime;

                prog = EasingFunctions.callName(easingFunction,this.buttonSize-0.1f,this.buttonSize,prog);

                transform.localScale = new Vector3(prog,prog,prog);

                if(this.animationStartTime + this.animationTime < now)
                {
                    this.animationStartTime=0f;
                }
            }
        }

        if(this.pushAndHold && this.push){
            if((Time.time * 1000)-this.pushStartTime>=500)
            {
                if((Time.time * 1000)-this.holdStartTime>=20){
                    this.ExecuteButton();
                    Global.soundManager.Play(soundName);
                    this.holdStartTime = Time.time * 1000;
                }
            }
        }

        if(this.autoExecute){
            float now = Time.time;
            float rate = (now - autoTime) / 10f;

            if(rate > 1f) 
            {
                rate = 1f;
                this.Execute();
                autoExecute = false;
            }
            
            if(bar!=null) bar.offsetMax = new Vector2(-barWidth*(1f-rate),barHeightMargin);
        }
        else{
            if(bar!=null) bar.offsetMax = new Vector2(-barWidth,barHeightMargin);
        }

        if(this.toggleStatus){
            if(this.toggleSpin != null){
                this.toggleSpin.transform.localRotation = Quaternion.Euler(0f,0f,this.spinAngle);
                this.spinAngle += 1f;
                if(this.spinAngle>=360f) this.spinAngle -= 360f;
            }
        }
        else{
            if(this.toggleSpin != null){
                if(this.spinAngle!=0f)
                {
                    this.spinAngle = 0f;
                    this.toggleSpin.transform.localRotation = Quaternion.Euler(0f,0f,this.spinAngle);
                }
            }
        }

        //튜토리얼 관련
        if(this.tutorialNo!=0){
            if(this.fingerPointer!=null){
                if(this.tutorialNo != Global.data.wealth.tutorial){
                    this.fingerPointer.EndObject();
                }
            }
            else{
                if(!this.tutorial){
                    if(this.tutorialNo == Global.data.wealth.tutorial)
                    {
                        this.fingerPointer = Instantiate(Global.controller.prefabList["FingerPointer"], new Vector3(0,0,0), Quaternion.identity,this.transform).GetComponent<FingerPointer>();

                        this.fingerPointer.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                        this.fingerPointer.transform.localScale = new Vector3(1,1,1);
                        this.fingerPointer.order = Calc.GetCanvasOrder(this.gameObject);
                        this.fingerPointer.Init(this.tutorialNo);
                        this.tutorial = true;
                    }
                }
                
            }
        }
    }

    public void AutoExecute(){
        AutoExecute(true);
    }
    public void AutoExecute(bool on){
        AutoExecute(on,autoExecuteTime);
    }
    public void AutoExecute(bool on,float time){
        if(on){
            this.autoExecute = true;
            this.autoTime = Time.time;
            this.autoExecuteTime = time;
        }
        else{
            this.autoExecute = false;
            this.autoTime = 0f;
        }
    }
    protected void ExecuteButton(){
        if(this.lockLevel!=0){
            if(this.lockLevel<=Global.data.level){
                this.Execute();
            }
            else{
                Global.controller.SmallNotice("not_enough_level");
            }
        }
        else{
            this.Execute();
        }
    }
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        if(this.toggle){
            this.toggleStatus = !this.toggleStatus;

            if(this.playerpref.Length>0){
                if(this.toggleStatus) PlayerPrefs.SetInt(this.playerpref, 1);
                else PlayerPrefs.SetInt(this.playerpref, 0);
            }
        }
        this.ExecuteButton();
        this.ExecuteEnd();
        this.Animation(true);
        this.push = false;
        this.DeletePointer();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        this.push = true;
        if(this.animation) transform.localScale = new Vector3(this.buttonSize-0.1f,this.buttonSize-0.1f,this.buttonSize-0.1f);
        this.pushStartTime = Time.time * 1000;
        this.holdStartTime = Time.time * 1000;
    
    }

    protected void Save(bool imp = false){
        if(saveList.Length>0){
            foreach(string s in saveList){
                Global.data.SaveDicAdd(s,imp);
            }
        }
    }
    
    protected void DeletePointer(){
        if(this.fingerPointer != null){
            this.fingerPointer.EndObject();
            this.fingerPointer = null;
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        this.push = false;
        this.Animation(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
    }
    public void Animation(bool isPlay){
        if(this.animation) {
            this.animationStartTime = Time.time * 1000;
     
            if(this.toggle){

                float size = this.buttonSize;
                if(this.toggleStatus){
                    size*=0.95f;
                    if(this.buttonImage != null)
                        this.buttonImage.color = this.buttonColor;
                }
                else {
                    if(this.buttonImage != null)
                        this.buttonImage.color = this.buttonClickedColor;
                }
                transform.localScale = new Vector3(size,size,size);
            }
        }
        

        if(isPlay) {
            Global.soundManager.Play(soundName);
        }
        
    }
    public virtual void Execute(){}
    public virtual void ExecuteEnd(){}
}
