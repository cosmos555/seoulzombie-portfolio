using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;
using Firebase;
using Firebase.Analytics;

public class TutorialButton : ButtonAnimation
{
    [SerializeField]
    private bool completed = false,blink = true;
    [SerializeField]
    private Image glow;
    [SerializeField]
    private LocalizeStringEvent content,title;
    [SerializeField]
    private List<Wealth> rewards;
    [SerializeField]
    private List<int> countList;
    private int count=0;
    [SerializeField]
    private Text countText;
    [SerializeField]
    private TMPro.TextMeshProUGUI rewardContent;
    [SerializeField]
    private GameObject wealthEffect;
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField]
    private Go go;

    [SerializeField]
    private GameObject closeButton;

    [System.Serializable]
    public class ButtonArray{
        public ButtonAnimation[] buttons;
    }
    [SerializeField]
    private ButtonArray[] buttonArray;

    private float alpha = 0.0f;
    private float speed = 1f;

    private int tutorial = -1;
    private int tutorialEnd;

    private bool ended = false;
    private bool dailyEnd = false;

    private int repetitionNo = 0;

    private List<int> dailyList = new List<int>();
    private List<int> repetitionList = new List<int>();

    private DB_Quest quest = null;

    private void Start()
    {
        base.Start();
        tutorialEnd = rewards.Count;

        //DB_Quest.
        DB_Quest.ForEachEntity(
            entity => 
            {
                if(!entity.noT){
                    if(entity.type=="repetition"){
                        repetitionList.Add(entity.no);
                    }
                    else if(entity.type=="daily"){
                        dailyList.Add(entity.no);

                    }
                }
            }
        );
    }
 
    void OnGUI(){
        base.OnGUI();

        if(completed){
            if(blink){
                blink = false;

                glow.DOColor(new Color(1, 1, 1, 0.0f),speed/2f);
                transform.parent.DOScale(1.05f,speed/2f).OnComplete(()=>{
                    glow.DOColor(new Color(1, 1, 1, 0.8f),speed/2f).SetEase(Ease.OutBounce);
                    transform.parent.DOScale(1f,speed/2f).SetEase(Ease.OutBounce).OnComplete(()=>{
                        blink=true;
                    });
                });
            }
            
        }
        else{
            if(glow.color.a!=0f){
                glow.color = new Color(1, 1, 1, 0f);
            } 
        }
        
        SetContent();
    }
    void BlinkItself(){
        if(completed){
            if(blink){
            alpha = Mathf.Lerp(alpha, 0.0f, speed);
            if(alpha < 0.1f)
                blink = false;
                        
            }
            else{
                alpha = Mathf.Lerp(alpha, 0.8f, speed);
                if(alpha > 0.75f)
                    blink = true;
            }  
            transform.localScale = new Vector3(1f+(alpha*0.1f),1f+(alpha*0.1f),1f+(alpha*0.1f)); 
        }
        else{
            alpha = 0f;
        }
        glow.color = new Color(1, 1, 1, alpha);
    }
    void CheckCompleted(){

        if(ended){
            

        }
        else if(tutorial < tutorialEnd) {
            if(completed) return;
            
            switch(tutorial){
                case 0:
                    count = 1;
                    break;
                case 1:
                    if(Global.player.equip.weapon != -1 && Global.player.equip.shoes != -1) count = 1;
                    break;
                case 2:
                    if(Global.data.quickslot[0].value != -1) count = 1;
                    break;
                case 3:
                    foreach(var pet in Global.data.pet){
                        if(pet.equip){
                            count = 1;
                            break;
                        }
                    }
                    break;
                case 4:
                    if(Global.player.attack) count = 1;
                    break;
                case 5:
                    if(Global.data.MapNo != 0) count = 1;
                    break;
                case 6:
                    count = Global.data.map[1].count;
                    break;
                case 7:
                    if(Global.data.map[2].open) count = 1;
                    break;
                case 8:
                    if(Global.data.wealth.weapon_summon_exp>=1) count = 1;
                    else if(Global.data.wealth.hat_summon_exp>=1) count = 1;
                    else if(Global.data.wealth.top_summon_exp>=1) count = 1;
                    else if(Global.data.wealth.bottom_summon_exp>=1) count = 1;
                    else if(Global.data.wealth.shoes_summon_exp>=1) count = 1;
                    break;
                case 9:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 10:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 11:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 12:
                    count = 0;
                    if(Global.data.wealth.adBuffExp1>0) count += 1;
                    if(Global.data.wealth.adBuffExp2>0) count += 1;
                    if(Global.data.wealth.adBuffExp3>0) count += 1;
                    if(Global.data.wealth.adBuffExp4>0) count += 1;
                    break;
                case 13:
                    if(Global.data.wealth.free_ticket_search<2) count = 1;
                    break;
                case 14:
                    if(Global.data.wealth.weapon_upgrade>=1) count = 1;
                    break;
                case 15:
                    if(Global.data.wealth.free_ticket_defence<2) count = 1;
                    break;
                case 16:
                    if(Global.data.wealth.skill_summon_exp>=1) count = 1;
                    break;
                case 17:
                    if(Global.data.wealth.active_upgrade>=1) count = 1;
                    break;
                case 18:
                    if(Global.data.map[6].open) count = 1;
                    break;
                case 19:
                    count = Global.data.wealth.tCnt;
                    break;
                case 20:
                    if(Global.data.map[11].open) count = 1;
                    break;
                case 21:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 22:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 23:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 24:
                    count = Global.data.wealth.tCnt;
                    break;
                case 25:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 26:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 27:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 28:
                    count = Global.data.wealth.tCnt;
                    break;
                case 29:
                    if(Global.data.map[21].open) count = 1;
                    break;
                case 30:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 31:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 32:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 33:
                    count = Global.data.wealth.tCnt;
                    break;
                case 34:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 35:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 36:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 37:
                    count = Global.data.wealth.tCnt;
                    break;
                case 38:
                    if(Global.data.map[31].open) count = 1;
                    break;
                case 39:
                    count = (int)Calc.Statlevel(Global.player.stat,"att");
                    break;
                case 40:
                    count = (int)Calc.Statlevel(Global.player.stat,"sat");
                    break;
                case 41:
                    count = (int)Calc.Statlevel(Global.player.stat,"mhp");
                    break;
                case 42:
                    if(Global.data.wealth.free_ticket_mine<2) count = 1;
                    break;
                case 43:
                    if(Global.data.passive[0].level>=1) count = 1;
                    break;
                case 44:
                    if(Global.data.wealth.cNick==0) count = 1;
                    break;
                case 45:
                    if(Global.data.quest[7].isComplete) count = 1;
                    break;
            }

            if(countList[tutorial]!=1){
                countText.text = "("+count+"/"+countList[tutorial]+")";
            }

            if(countList[tutorial]<=count){
                completed = true;
            }
        }
    }
    void SetContent(){
        if(ended){

            if(quest == null){
                dailyEnd = true;
                int questIdx = 0;
                foreach(int questNo in dailyList){
                    if(!Global.data.quest[questNo].isComplete){
                        dailyEnd = false;
                        questIdx = questNo;
                        break;
                    }
                }
                if(dailyEnd){
                    questIdx = repetitionList[repetitionNo];
                }

                quest = DB_Quest.Entity(questIdx);

                this.content.StringReference.SetReference("UI_String", "quest_name_"+quest.objectName);
                this.content.RefreshString();

                this.title.StringReference.SetReference("UI_String", quest.type+"_quest_title");
                this.title.RefreshString();

                if(quest.type=="daily")
                    titleText.color = new Color(1f,0.95f,0);
                else if(quest.type=="repetition")
                    titleText.color = new Color(0.25f,1f,0);


                rewardContent.text = GetRewardString(quest.rewardType)+" "+quest.reward.ToString("#,#0");
            }
            else{
                if(Global.data.quest[quest.no].count>=quest.objectCount){
                    completed = true;
                }
                countText.text = "("+Global.data.quest[quest.no].count+"/"+quest.objectCount+")";
            }

            if(!closeButton.activeSelf)
                closeButton.SetActive(true);

        }
        else if(Global.data.wealth.tutorial != tutorial){
            tutorial = Global.data.wealth.tutorial;
            completed = false;
            count = 0;

            if(tutorial >= tutorialEnd) {
                Global.data.PlayerSetWealth(68,999999);
                Global.data.SaveDicAdd("wealth",true);
                ended = true;
                return ;
            }

            //특수한 경우들
            if(tutorial==5){
                Global.data.map[1].open = true;
                this.go.OnOff(true);


                DB_Map map = DB_Map.Entity(1);

                DB_MapGroup mapGroup = DB_MapGroup.Entity(map.mapGroup);
        
                string name = Str.LocalizedStr("MapGroupName",mapGroup.name)+" "+(map.no - (mapGroup.no-1)*10);

                
                SmallNotice n = Global.controller.SmallNotice("map_open",new[] {new{name=name}});

                Global.data.SaveDicAdd("map",true);

                Global.controller.Reposition();
            }

            if(buttonArray[tutorial]!=null){
                foreach(var button in buttonArray[tutorial].buttons){
                    if(button!=null){
                        FingerPointer pointer = Instantiate(Global.controller.prefabList["FingerPointer"], new Vector3(0,0,0), Quaternion.identity,button.transform).GetComponent<FingerPointer>();

                        pointer.transform.SetParent(button.transform);
                        pointer.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                        pointer.transform.localScale = new Vector3(1,1,1);
                        pointer.order = Calc.GetCanvasOrder(button.gameObject);
                        
                        pointer.Init(tutorial);
                        switch(button.name){
                            case "AdsBuffButton":
                            case "Status Button":
                            case "Inventory Button":
                            case "Skill Button":
                            case "Summon Button":
                            case "Shop Button":
                                pointer.transform.rotation = Quaternion.Euler(0f,0f,180f);
                                break;
                            default:
                                pointer.transform.rotation = Quaternion.Euler(0f,0f,0);
                                break;
                        }
                        
                        button.fingerPointer = pointer;
                    }
                    
                }
            }
            

            if(countList[tutorial]==1)
                countText.text = "";

            this.content.StringReference.SetReference("Tutorial", "tutorial_"+tutorial);
            this.content.RefreshString();
            
            string rewardStr = "";

            var sType = new Wealth().GetType();
            var fields = sType.GetFields();
            
            foreach(var member in fields) {  //능력치 빼기
                int value = System.Convert.ToInt32(member.GetValue(rewards[tutorial]));
                if(value == 0) continue;
                rewardStr += GetRewardString(member.Name)+" "+value+"\n";
            }
            rewardContent.text = rewardStr;

            if(closeButton.activeSelf)
                closeButton.SetActive(false);
        }
        CheckCompleted();
    }

    string GetRewardString(string type){
        string rewardStr = "";
        if(type == "dia"){
            rewardStr = "<sprite=0>";
        }
        else if(type == "gold"){
            rewardStr = "<sprite=3>";
        }
        else if(type == "part_weapon"){
            rewardStr = "<sprite=7>";
        }
        else if(type == "part_cloth"){
            rewardStr = "<sprite=6>";
        }
        else if(type == "item_summon_token"){
            rewardStr = "<sprite=20>";
        }
        else if(type == "skill_summon_token"){
            rewardStr = "<sprite=21>";
        }
        else if(type == "dice"){
            rewardStr = "<sprite=19>";
        }

        return rewardStr;
    }

    public void RefreshForQuestButton(int questNo){
        //일일, 반복 퀘스트 전용
        if(quest!=null){
            if(quest.no == questNo){
                if(quest.type == "repetition"){
                    repetitionNo++;
                    if(repetitionNo >= repetitionList.Count)
                        repetitionNo = 0;
                }
                quest = null;
                completed = false;
            }
            
        }
        
    }

    public override void Execute()
    {
        transform.parent.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f);
        if(completed){
            if(ended){
                if(quest!=null){
                    int count = Global.data.quest[quest.no].count;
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

                    rwd += Global.data.quest[quest.no].reward;

                    if(rwd>0){
                
                        if(quest.rewardType == "dice"){
                            Global.data.PlayerGetWealth(11,rwd);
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

                            GameObject e = Instantiate(wealthEffect, transform.position, Quaternion.identity,Global.controller.transform);
                            e.GetComponent<WealthEffect>().Wealth = wealth;
                        }
                            

                        if(quest.type == "daily"){
                            if(rCount>=1){
                                Global.data.quest[quest.no].count = 0;
                                Global.data.quest[quest.no].isComplete = true;
                                Global.data.QuestCheckByNo(7);  //일일퀘 모두 완료
                            }
                        }
                        else
                            Global.data.quest[quest.no].count -= objCount * rCount;
                        Global.data.quest[quest.no].reward = 0;
                        Global.data.SaveDicAdd("quest",true);

                        if(quest.type == "repetition"){
                            repetitionNo++;
                            if(repetitionNo >= repetitionList.Count)
                                repetitionNo = 0;
                        }

                        FirebaseAnalytics.LogEvent("Quest",
                        new Firebase.Analytics.Parameter("ID", Global.data.PlayfabCharId),
                        new Firebase.Analytics.Parameter("QuestId", quest.no),
                        new Firebase.Analytics.Parameter("rewardType", quest.rewardType),
                        new Firebase.Analytics.Parameter("Count", rwd));

                        
                        quest = null;
                        completed = false;
                    }
                }
                
            }
            else{
                FirebaseAnalytics.LogEvent("Tutorial",
                    new Firebase.Analytics.Parameter("ID", Global.data.PlayfabCharId),
                    new Firebase.Analytics.Parameter("TutorialNo", Global.data.wealth.tutorial));

                Global.data.PlayerGetWealth(68,1);
                
                Global.data.PlayerSetWealth(69,0);
                GameObject e = Instantiate(wealthEffect, transform.position, Quaternion.identity,Global.controller.transform);
                e.GetComponent<WealthEffect>().Wealth = rewards[tutorial];
            }
            
            Global.soundManager.Play("ClickSuccess");
        }
    }
}
