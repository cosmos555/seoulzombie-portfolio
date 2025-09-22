using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestWindow : Window
{

    [SerializeField]
    private GameObject questRow;

    [SerializeField]
    private Transform repetitionQuestListContent, dailyQuestListContent;
    [SerializeField]
    private GameObject repetitionQuestList, dailyQuestList;
    [SerializeField]
    private List<QuestButton> repetitionQuestButtonList, dailyQuestButtonList;
    public List<QuestButton> RepetitionQuestButtonList{
        get{return this.repetitionQuestButtonList;}
    }
    public List<QuestButton> DailyQuestButtonList{
        get{return this.dailyQuestButtonList;}
    }

    
    public void AcquireAllQuest(){
        if(this.tap == "repetition"){
            foreach(QuestButton qb in this.repetitionQuestButtonList){
                qb.Execute();
            }
        }
        else if(this.tap == "daily"){
            foreach(QuestButton qb in this.dailyQuestButtonList){
                qb.Execute();
            }
        }
    }
    protected override void TapRefresh(){
        if(this.tap == "repetition"){
            this.repetitionQuestList.SetActive(true);
            this.dailyQuestList.SetActive(false);
        }
        else if(this.tap == "daily"){
            this.repetitionQuestList.SetActive(false);
            this.dailyQuestList.SetActive(true);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
       this.TapRefresh();
       DB_Quest.ForEachEntity(
            entity => 
            {
                
                if(entity.type=="repetition"){
                    GameObject p = Instantiate(this.questRow, new Vector3(0f,0f,0f), Quaternion.identity, repetitionQuestListContent);
                    QuestRow qr = p.GetComponent<QuestRow>();
                    qr.QuestNo = entity.no;
                    repetitionQuestButtonList.Add(qr.Button);
                }
                else if(entity.type=="daily"){
                    GameObject p = Instantiate(this.questRow, new Vector3(0f,0f,0f), Quaternion.identity, dailyQuestListContent);
                    QuestRow qr = p.GetComponent<QuestRow>();
                    qr.QuestNo = entity.no;
                    dailyQuestButtonList.Add(qr.Button);
                }

            }
        );
    }


    // Update is called once per frame
    void OnGUI()
    {
        
    }

    
}
