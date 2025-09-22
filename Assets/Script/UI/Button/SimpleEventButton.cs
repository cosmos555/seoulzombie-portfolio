using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SimpleEventButton : ButtonAnimation
{
    
    public delegate void func();
    public func callback;

    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private bool active = true;
    public bool Active{
        get{return active;}
        set{
            if(active!=value)
            {
                active = value;
                Set();
            }
        }
    }

    private void Start()
    {
        base.Start();
    }

    private void Set(){
        if(active){
            this.animation = true;
            Color _color = this.text.color;
            _color.a = 1f;
            this.text.color = _color;
            _color = this.buttonImage.color;
            _color.a = 1f;
            this.buttonImage.color = _color;
        }
        else{
            this.animation = false;
            Color _color = this.text.color;
            _color.a = 0.3f;
            this.text.color = _color;
            _color = this.buttonImage.color;
            _color.a = 0.3f;
            this.buttonImage.color = _color;
            transform.localScale = new Vector3(this.buttonSize,this.buttonSize,this.buttonSize);
        }
    }
 
    void OnGUI(){
        base.OnGUI();
        
    }

    public override void Execute()
    {
        if(!active) return;
        if(callback != null)
            callback();
    }
}
