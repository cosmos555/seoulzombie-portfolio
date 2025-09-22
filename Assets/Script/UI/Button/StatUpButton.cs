using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class StatUpButton : ButtonAnimation
{
    private ButtonAnimation buttonAnimation; 
    
    [SerializeField]
    private GameObject statObject;

    public string stat;

    private int raise=0;

    
    private int mul = 1;
    public int Mul{
        get{return mul;}
        set{mul = value;}
    }

    private void Start()
    {
        base.Start();
        
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    void Emphasis(){
        statObject.transform.DOScale(0.8f,0f).OnComplete(()=>{
            statObject.transform.DOScale(1f,0.2f).SetEase(Ease.OutElastic);
        });
    }

    public override void Execute()
    {
        long price = 0;
        switch(stat){
            case "att":
                price = Calc.PriceAtt(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.att += (Calc._ratt*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "mhp":
                price = Calc.PriceMhp(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.mhp += (Calc._rmhp*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "msp":
                price = Calc.PriceMsp(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.msp += (Calc._rmsp*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "rhp":
                price = Calc.PriceRhp(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.rhp += (Calc._rrhp*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "sat":
                price = Calc.PriceSat(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.sat += (Calc._rsat*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "cat":
                price = Calc.PriceCat(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.cat += (Calc._rcat*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
            case "def":
                price = Calc.PriceDef(Global.data.stat,mul);
                if(price<=Global.data.wealth.exp){
                    Global.data.PlayerGetExp(-price);
                    Global.data.stat.def += (Calc._rdef*mul);
                    raise+=mul;
                    Emphasis();
                }
                else Global.controller.SmallNotice("not_enough_exp");
            break;
        }
    }

    public override void ExecuteEnd(){
        Global.data.SaveDicAdd("stat",true);
        Global.data.SaveDicAdd("wealth",true);

        Global.data.RefreshLevel();

        Global.data.RefreshCombat(true);

        Global.data.QuestCheckByNo(2,raise);
        raise=0;
    }
}
