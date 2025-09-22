using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class QuestRow : MonoBehaviour
{
    [SerializeField]
    private Text reward;

    [SerializeField]
    private QuestButton button;
    public QuestButton Button{
        get{
            return button;
        }
    }

    [SerializeField]
    private int questNo;
    public int QuestNo{
        set{
            questNo = value;
        }
        get{
            return questNo;
        }
    }


    private bool canComplete = false;

    [SerializeField]
    private Gauge gauge;

    [SerializeField]
    private LocalizeStringEvent questTitle,typeText;
    [SerializeField]
    private TMPro.TextMeshProUGUI questReward,rewardTypeText;

    [SerializeField]
    private Image typeImage;

    [SerializeField]
    private GameObject complete;

    [SerializeField]
    private SmallExplain rewardExplain;


    private DB_Quest quest;
    void Start()
    {
        quest = DB_Quest.Entity(questNo);

        questTitle.StringReference.SetReference("UI_String", "quest_name_"+quest.objectName);
        questTitle.RefreshString();

        questReward.text = "<sprite name="+quest.rewardType+"> "+quest.reward.ToString("#,#0");
        rewardTypeText.text = "<sprite name="+quest.rewardType+">";

        rewardExplain.Content = quest.rewardType;

        button.QuestNo = questNo;

        typeText.StringReference.SetReference("UI_String", quest.type);
        typeText.RefreshString();

        if(quest.type == "daily")typeImage.color = new Color32(0,173,7,255);
        else if(quest.type == "repetition")typeImage.color = new Color32(173,125,0,255);
        
        //일일 00AD07
        //반복 AD7D00

    }

    public void Reset(){
        this.canComplete = false;
        this.transform.SetAsLastSibling();
    }

    void OnGUI(){
        if(Global.data.quest[questNo].isComplete){
            if(!complete.activeSelf) {
                complete.SetActive(true);
                this.transform.SetAsLastSibling();
            }
        }
        else{
            if(complete.activeSelf) complete.SetActive(false);

            int count = Global.data.quest[questNo].count;
            int objCount = quest.objectCount;

            if(quest.type == "daily"){
                if(count > objCount) count = objCount;
            }
            

            int rwd = Mathf.FloorToInt(count/objCount);
            rwd = rwd * quest.reward;

            rwd += Global.data.quest[questNo].reward;   //쌓여있던보상

            reward.text = rwd.ToString("#,#0");

            if(rwd>0){
                button.SetColor(true);
                if(!canComplete) 
                {
                    canComplete = true;
                    this.transform.SetAsFirstSibling();
                }
            }
            else{
                button.SetColor(false);
            }


            gauge.SetGauge(objCount);
            gauge.SetValue(count);
        }

        

    }
  
}
