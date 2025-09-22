using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiceStatRow : ButtonAnimation
{
    [SerializeField]
    private Text statNameText;
    [SerializeField]
    private float statValue;
    public float StatValue{
        get{
            return statValue;
        }
        set{
            statValue = value;
            SetText();
        }
    }
    [SerializeField]
    private string statName;
    public string StatName{
        get{
            return statName;
        }
        set{
            statName = value;
            SetText();
        }
    }
    [SerializeField]
    private Image backImage;

    [SerializeField]
    private bool locked;
    public bool Locked{
        get{
            return locked;
        }
        set{
            locked = value;
            SetLock();
        }
    }

    [SerializeField]
    private int index;
    public int Index{
        get{
            return index;
        }
        set{
            index = value;
        }
    }

    [SerializeField]
    private DiceStat diceStat;
    public DiceStat DiceStat{
        get{
            return diceStat;
        }
        set{
            diceStat = value;
        }
    }

    [SerializeField]
    private int grade;
    public int Grade{
        get{
            return grade;
        }
    }

    [SerializeField]
    private Image lockImage;
    public void SetLock(){
        lockImage.color = locked?Color.white:new Color(1,1,1,0.5f);
    }


    // Start is called before the first frame update
    void Start()
    {
        base.Start();
    }

    public void SetText(){
        if(statValue != 0){

            if(statName=="moveSpeed"){
                string t = Str.LocalizedStr("UI_String", statName);
                t += " + "+Calc.StatToString(statValue,statName);
                statNameText.text = t;
            }
            else{
                string t = Str.LocalizedStr("UI_String", statName);
                t += " + "+Calc.StatToString(statValue,statName);
                statNameText.text = t;
            }
            
            
        }
        else{
            statNameText.text = Str.LocalizedStr("UI_String", "needOptionChange");
        }
        this.grade = 0;
        switch(statName){
            
            case "criticalRate":
                this.grade = Mathf.FloorToInt(statValue/0.01f);
            break;
          
            case "attInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
      
            case "mhpInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
       
            case "satInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
         
            case "catInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
      
            case "defInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
           
            case "attSpeedInc":
                this.grade = Mathf.FloorToInt(statValue/0.05f);
            break;
          
            case "moveSpeed":
                this.grade = Mathf.FloorToInt(statValue/1f);
            break;
         
            case "goldInc":
                this.grade = Mathf.FloorToInt(statValue/0.02f);
            break;
         
            case "expInc":
                this.grade = Mathf.FloorToInt(statValue/0.02f);
            break;
          
            case "dropInc":
                this.grade = Mathf.FloorToInt(statValue/0.02f);
            break;
        }
        backImage.color = Calc.GradeColor(this.grade,true);
    }

    void OnGUI(){
        base.OnGUI();
    }

    public override void Execute()
    {
        diceStat.SetLock(index);
    }
}
