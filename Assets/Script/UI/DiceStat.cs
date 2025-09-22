using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceStat : MonoBehaviour
{
    [SerializeField]
    private List<StatPair> statList = new List<StatPair>();
    
    [SerializeField]
    private List<DiceStatRow> statRowList = new List<DiceStatRow>();

    [SerializeField]
    private GameObject diceStatRowPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void SetStat(List<StatPair> statList){
        this.statList = statList;
        Set();
    }
    public List<StatPair> GetStat(){
        return statList;
    }
    //비율 능력치

    // //기타 능력치
    public bool RollDice(){
        bool success = false;
        foreach(StatPair stat in statList){
            if(!stat.locked)
            {
                bool confirm = true;
                
                string name = stat.name;
                float value = stat.value;

                do{
                    int type = Random.Range(1,12);
                    int grade = Random.Range(1,101);


                    if(grade<=30) grade = 1;
                    else if(grade<=55) grade = 2;
                    else if(grade<=75) grade = 3;
                    else if(grade<=90) grade = 4;
                    else grade = 5;
                    switch(type){
                        case 1: 
                            stat.name = "criticalRate";
                            stat.value = 0.01f * grade;
                        break;
                        case 2: 
                            stat.name = "attInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 3: 
                            stat.name = "mhpInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 4: 
                            stat.name = "satInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 5: 
                            stat.name = "catInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 6: 
                            stat.name = "defInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 7: 
                            stat.name = "attSpeedInc";
                            stat.value = 0.05f * grade;
                        break;
                        case 8: 
                            stat.name = "moveSpeed";
                            stat.value = 1f * grade;
                        break;
                        case 9: 
                            stat.name = "goldInc";
                            stat.value = 0.02f * grade;
                        break;
                        case 10: 
                            stat.name = "expInc";
                            stat.value = 0.02f * grade;
                        break;
                        case 11: 
                            stat.name = "dropInc";
                            stat.value = 0.02f * grade;
                        break;
                    }
                    
                    if(stat.name == name && stat.value == value){
                        confirm = true;
                    }
                    else {
                        confirm = false;
                    }

                }while(confirm);


                success = true;
            }
        }
        
        if(success) {
            Set();
            
        }
        return success;
    }
    public bool ConfirmMax(){
        foreach(DiceStatRow dsr in statRowList){
            if(!dsr.Locked){
                if(dsr.Grade>=5){
                    return true;
                }
            }
        }
        return false;
    }
    public void Clear(){
        foreach(DiceStatRow dsr in statRowList){
            Destroy(dsr.gameObject);
        }
        statRowList.Clear();
    }
    public void Set(){
        Clear();
        foreach(StatPair stat in statList){
            GameObject go = Instantiate(diceStatRowPrefab, transform);
            DiceStatRow dsr = go.GetComponent<DiceStatRow>();
            dsr.StatName = stat.name;
            dsr.StatValue = stat.value;
            dsr.Locked = stat.locked;
            dsr.Index = statList.IndexOf(stat);
            dsr.DiceStat = this;
            statRowList.Add(dsr);
        }
    }
    public void SetLock(int index){
        statList[index].locked = !statList[index].locked;
        Set();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
