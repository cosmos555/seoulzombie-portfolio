using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class WealthBox : MonoBehaviour
{
    // Start is called before the first frame update
    private long value;
    private long _value = -1;

    [SerializeField]
    private string type;

    [SerializeField]
    private bool danwee = false;

    
    [SerializeField]
    private GameObject icon;
    [SerializeField]
    private Text text;
    public GameObject Icon{
        get{return icon;}
    }

    [SerializeField]
    private bool inAnimate = false;

    void Start()
    {

    }

    // Update is called once per frame
    void OnGUI()
    {
        this.SetValue();


        if(value!=_value){

            _value = value;
            this.Reaction();
            if(this.danwee)
                this.text.text = Calc.NumberStr(_value);
            else
                this.text.text = _value.ToString("#,#0");
        }


    }

    void Reaction(){
        if(!inAnimate){
            inAnimate = true;

            icon.transform.DOScale(1.3f,0f).OnComplete(()=>{
                icon.transform.DOScale(1f,0.6f).SetEase(Ease.OutElastic).OnComplete(()=>{
                    inAnimate = false;
                });
            });
        }
    }

    void SetValue(){
        switch(type){
            case "search":
                this.value = Global.data.wealth.ticket_search + Global.data.wealth.free_ticket_search;
            break;
            case "defence":
                this.value = Global.data.wealth.ticket_defence + Global.data.wealth.free_ticket_defence;
            break;
            case "mine":
                this.value = Global.data.wealth.ticket_mine + Global.data.wealth.free_ticket_mine;
            break;
            case "raid":
                this.value = Global.data.wealth.ticket_raid + Global.data.wealth.free_ticket_raid;
            break;
            case "exp":
                this.value = Global.data.wealth.exp;
            break;
            case "sp":
                this.value = Global.data.wealth.sp;
            break;
            case "relic":
                this.value = Global.data.wealth.relic;
            break;
            case "pvp":
                this.value = Global.data.wealth.ticket_pvp + Global.data.wealth.free_ticket_pvp;
            break;
            default:
                this.value = (int)System.Convert.ToInt32(new Wealth().GetType().GetField(type).GetValue(Global.data.wealth));
            break;
        }
    }
}
