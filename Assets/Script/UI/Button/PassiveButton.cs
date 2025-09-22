using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class PassiveButton : StuffButton
{
    private List<UnityEngine.UI.Extensions.UILineRenderer> line;
    public List<UnityEngine.UI.Extensions.UILineRenderer> Line{
        set{line = value;}
        get{return line;}
    }

    [SerializeField]
    private GameObject possible;

    private DB_Passive passive;

    private SkillWindow skillWindow;
    public SkillWindow SkillWindow{
        set{skillWindow = value;}
    }

    private bool needRefresh = false;
    public bool NeedRefresh{
        get{return needRefresh;}
        set{needRefresh = value;}
    }

    private void Start()
    {
        base.Start();
        
        this.passive = DB_Passive.Entity(this.stuff.value);
        
    }

    protected override void refresh(){
        if(this.passive==null) this.passive = DB_Passive.Entity(this.stuff.value);
        
        this.counter.text = "";
        this.upgradeText.text = this.stuff.upgrade+" LV";
        if(this.stuff.upgrade>0){
            this.nothave.SetActive(false);
            this.possible.SetActive(false);
            int i=0;
            foreach(var l in this.line){
                    l.LineThickness = 10f;
                    l.color = new Color(0.5f,1f,0.5f,0.8f);
                i++;
            }
            foreach(int pn in this.passive.relative){
                this.skillWindow.PassiveSkills[pn].NeedRefresh = true;
            }
        }
        else{
            bool possibleToLearn = false;
            if(this.passive.before!=null){
                foreach(int pn in this.passive.before){
                    if(Global.data.passive[pn].level>0){
                        possibleToLearn = true;
                        break;
                    }
                }
            }
            else possibleToLearn = true;
            
            if(possibleToLearn) {
                this.possible.SetActive(true);
                this.nothave.SetActive(false);
            }
            else {
                this.nothave.SetActive(true);
                this.possible.SetActive(false);
            }
            foreach(var l in this.line){
                l.LineThickness = 10f;
                l.color = new Color(1f,1f,1f,0.5f);
            }
        }
        

        this.upgrade = this.stuff.upgrade;
    }
    
    void OnGUI()
    {
        base.OnGUI();
        if(this.needRefresh){
            this.refresh();
            this.needRefresh = false;
        }
    }

    
}
