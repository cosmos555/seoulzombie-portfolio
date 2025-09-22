using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Firebase;
using Firebase.Analytics;

public class QuestButton : ButtonAnimation
{
    [SerializeField]
    private int questNo;
    public int QuestNo{
        get{return questNo;}
        set{questNo = value;}
    }

    [SerializeField]
    private GameObject effect;

    [SerializeField]
    private Image image;

    [SerializeField]
    private Ricimi.Gradient gradient;

    private bool isOn = false;
    
    private QuestRow row;
   
    private void Start()
    {
        base.Start();

        row = GetComponentInParent<QuestRow>();
    }
 
    void OnGUI(){
        base.OnGUI();
    }

    public void SetColor(bool isOn){
        if(isOn == this.isOn) return;
        if(isOn){
            gradient.Color1 = new Color32(3,189,91,255);
            gradient.Color2 = new Color32(66,142,235,255);
            image.enabled = false;
            image.enabled = true;
        }
        else{
            gradient.Color1 = new Color32(3,189,91,0);
            gradient.Color2 = new Color32(66,142,235,165);
            image.enabled = false;
            image.enabled = true;
        }
        this.isOn = isOn;
    }

    public override void Execute()
    {
        if(Global.data.quest[questNo].isComplete){
            return;
        }

        var quest = DB_Quest.Entity(questNo);

        int count = Global.data.quest[questNo].count;
        int objCount = quest.objectCount;
        if(quest.type == "daily"){
            if(count > objCount) count = objCount;
        }
        int rCount = Mathf.FloorToInt(count/objCount);

        int rwd = 0;
        
        if(rCount>=1)
        {
            rwd = Mathf.FloorToInt(count/objCount);
            rwd = rwd * quest.reward;
        }

        rwd += Global.data.quest[questNo].reward;
        

        if(rwd>0){
            
            Global.soundManager.Play("ClickSuccess");

            row.Reset();

            if(effect!=null){
                
                if(quest.rewardType == "dice"){
                    Global.data.PlayerGetWealth(11,rwd);
                    ///Global.data.wealth.dice += rwd;
                    Global.controller.SmallNotice("get_dice",new[] {new{count=rwd.ToString("#,#0")}});
                }
                else{
                    Wealth wealth = new Wealth();
                
                    if(quest.rewardType == "gold"){
                        wealth.gold += rwd;
                    }
                    else if(quest.rewardType == "dia"){
                        wealth.dia += rwd;
                    }

                    GameObject e = Instantiate(effect, transform.position, Quaternion.identity,Global.controller.transform);
                    e.GetComponent<WealthEffect>().Wealth = wealth;

                    
                }
                
            }

            //튜토리얼 버튼을 위한 처리
            Global.controller.TutorialButton.RefreshForQuestButton(quest.no);


            if(quest.type == "daily"){
                if(rCount>=1){
                    Global.data.quest[questNo].count = 0;
                    Global.data.quest[questNo].isComplete = true;
                    Global.data.QuestCheckByNo(7);  //일일퀘 모두 완료
                }
            }
            else
                Global.data.quest[questNo].count -= objCount * rCount;
            Global.data.quest[questNo].reward = 0;
            Global.data.SaveDicAdd("quest",true);

            FirebaseAnalytics.LogEvent("Quest",
            new Firebase.Analytics.Parameter("ID", Global.data.PlayfabCharId),
            new Firebase.Analytics.Parameter("QuestId", questNo),
            new Firebase.Analytics.Parameter("rewardType", quest.rewardType),
            new Firebase.Analytics.Parameter("Count", rwd));
        }
        
        
    }

    public override void ExecuteEnd(){
        
    }
}
