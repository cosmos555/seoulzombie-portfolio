using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using TMPro;
using DG.Tweening;


public class ActivePopup : Popup
{
    [SerializeField]
    private GameObject quitButton,equipButton,upgradeButton,image,star;
    public int activeNo=0;

    [SerializeField]
    private LocalizeStringEvent name,defaultExplain,explain;
    [SerializeField]
    private TMPro.TextMeshProUGUI conditionExplain;
    [SerializeField]
    private TMPro.TextMeshProUGUI upgradePrice;
    [SerializeField]
    private Text levelText,weaponType,nothave;

    public int gold,maxCount=0;

    [SerializeField]
    private Image borderImage;

    private List<GameObject> stars = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        this.Refresh();

    }

    public void Upgrade(){
        this.Refresh();
    }
    private void SetGrade(int grade){
        for(int x=0;x<stars.Count;x++){
            Destroy(stars[x]);
        }
       
        Color gradeColor = Calc.GradeColor(grade);

        for(int x=0;x<grade;x++){
            GameObject g = Instantiate(star, this.borderImage.transform.position, Quaternion.identity);
            float posx = ((float)x*28)-(Mathf.Floor((float)grade/2f))*28 + (14*((grade+1)%2));

            g.transform.parent = this.borderImage.transform;
            g.transform.localScale = new Vector3(1f,1f,1f);
            g.GetComponent<RectTransform>().anchoredPosition  = new Vector3(posx,0f,0f);
            g.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f,1f);
            g.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f,1f);

            g.GetComponent<Image>().color = gradeColor;

            stars.Add(g);
        }
        this.borderImage.color = gradeColor;
    }

    void Refresh(){
        if(Global.info != null)
        {
            var skill = DB_Active.Entity(this.activeNo);
            if(skill != null){
                int upgrade = Global.data.active[this.activeNo].upgrade;
                maxCount=0;
                if(upgrade>=120){
                    levelText.text = "LV. MAX";
                    upgradeButton.SetActive(false);
                }
                else
                    levelText.text = "LV. "+upgrade;

                ActiveSpec activeSpec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();


                ActiveSpec lActiveSpec = ScriptableObject.CreateInstance<ActiveSpec> ();
                
                lActiveSpec = Calc.Mul(skill.lValue as ActiveSpec,(float)upgrade) as ActiveSpec;
                
                activeSpec = Calc.Sum(skill.value as ActiveSpec,lActiveSpec) as ActiveSpec;

                activeSpec = Calc.Min(activeSpec,skill.mValue as ActiveSpec) as ActiveSpec;

                //근원거리 추가 공격력 계산
                long addedAtt = 0;
                if(Global.player.attackType<=2)
                    addedAtt = Convert.ToInt64(activeSpec.attRate * Calc.ResultStat(Global.player.rStat,"closeAtt"));
                else
                    addedAtt = Convert.ToInt64(activeSpec.attRate * Calc.ResultStat(Global.player.rStat,"rangeAtt"));

                    
                activeSpec.minRange /= 50f;
                activeSpec.maxRange /= 50f;

                
                //계수 계산 표기를 위한 계산
                activeSpec.satDamage = Convert.ToInt64(activeSpec.satRate * Calc.ResultStat(Global.player.rStat,"sat"))+activeSpec.satDamage;
                activeSpec.attDamage = Convert.ToInt64(activeSpec.attRate * Calc.ResultStat(Global.player.rStat,"att"))+activeSpec.attDamage+addedAtt;

                ActiveSpecExplain activeSpecExplain = new ActiveSpecExplain(activeSpec);

                
                int grade = upgrade/10;
                if(grade>7) grade = 7;
                SetGrade(grade);

                
                if((upgrade+1)%10==0) maxCount = 0 + (upgrade+1)/10;
                
  
                string priceText = "";
                gold = (3000*(upgrade+1));
                if(maxCount>0){
                    if(Global.data.active[this.activeNo].count>maxCount)
                        priceText += "<color=#00ff00>"+(Global.data.active[this.activeNo].count-1)+"/"+maxCount+"</color>\n";
                    else
                        priceText += (Global.data.active[this.activeNo].count-1)+"/"+maxCount+"\n";
                }
                
                priceText += "<sprite=3> "+gold.ToString("#,#0");
                upgradePrice.text = priceText;

                string wType = "";
                if(skill.weapon.Contains("melee")) wType += Str.LocalizedStr("UI_String", "melee")+"\n";
                if(skill.weapon.Contains("staff")) wType += Str.LocalizedStr("UI_String", "staff")+"\n";
                if(skill.weapon.Contains("rifle")) wType += Str.LocalizedStr("UI_String", "rifle")+"\n";
                weaponType.text = wType;
                    
                
                var img = this.image.GetComponent<Image>();
                img.sprite = skill.icon;


                name.StringReference.SetReference("ActiveName", skill.name);
                name.RefreshString();
                
                defaultExplain.StringReference.Arguments = new[]{activeSpecExplain};
                if(activeSpec.minRange==0f && activeSpec.maxRange==0f)
                    defaultExplain.StringReference.SetReference("UI_String", "ActiveDefaultExplain_1");
                else{
                    if(activeSpec.minRange!=0f){
                        if(activeSpec.maxRange==0f) defaultExplain.StringReference.SetReference("UI_String", "ActiveDefaultExplain_3");
                        else defaultExplain.StringReference.SetReference("UI_String", "ActiveDefaultExplain_4");
                    }
                    else defaultExplain.StringReference.SetReference("UI_String", "ActiveDefaultExplain_2");
                }
                defaultExplain.RefreshString();

                explain.StringReference.Arguments = new[]{activeSpecExplain};
                explain.StringReference.SetReference("ActiveExplain", ""+this.activeNo);
                explain.RefreshString();


                string conExpl = "";
                for(int x=0;x<activeSpec.condition.Length;x++){//컨디션 설명 제작
                    
                    int conNo = activeSpec.condition[x].no;
                    var conditionInfo = DB_Condition.Entity(conNo);
                    int level = Mathf.FloorToInt(activeSpec.condition[x].level);
                    conExpl += "<color=#00FF00>"+level+"</color>Lv. "+Str.LocalizedStr("ConditionName", conditionInfo.name)+"\n";
                    if(conditionInfo.explain)
                        conExpl += "<color=#AAAAAA>"+Str.LocalizedStr("ConditionExplain", conditionInfo.name)+"</color>\n";
                    
                    Condition con = conditionInfo.prefab.GetComponent<Condition>();
                    for(int i=0;i<con.deal.Length;i++){
                        Deal deal = new Deal();

                        deal = Calc.MulDeal(con.lDeal[i].deal,(float)(level-1));
                        deal = Calc.SumDeal(con.deal[i].deal,deal);
                        deal = Calc.MinDeal(deal,con.mDeal[i].deal);

                        var dType = deal.GetType();
                        var dfields = dType.GetFields();
                        foreach(var member in dfields) {  //능력치 순회
                            if(member.GetValue(deal) is Int64){
                                long val = System.Convert.ToInt64(member.GetValue(deal));
                                if(val==0) continue;

                                conExpl += "<color=#00FF00>"+val+"</color> Dmg ";
                            }
                            else if(member.GetValue(deal) is Int32){
                                int val = System.Convert.ToInt32(member.GetValue(deal));
                                if(val==0) continue;

                                conExpl += "<color=#00FF00>"+val+"</color> Dmg ";
                            }
                            else if(member.GetValue(deal) is Single){
                                float val = System.Convert.ToSingle(member.GetValue(deal));
                                if(val==0f) continue;

                                string name = Str.LocalizedStr("UI_String", member.Name);
                                conExpl += name+" <color=#00FF00>"+(val*100).ToString("F2") + "%</color> "+Str.LocalizedStr("UI_String", "damage")+" ";
                            }
                        }
                        if(i==0) conExpl += "\n";
                    }


                    Stat stat = new Stat();
                    stat = Calc.MulStat(con.lStat,(float)(level-1));
                    stat = Calc.SumStat(con.stat,stat);
                    stat = Calc.MinStat(stat,con.mStat);
                    Calc.Log("moveSpeed : "+stat.moveSpeed);

                    var sType = stat.GetType();
                    var fields = sType.GetFields();
                    foreach(var member in fields) {  //능력치 순회
                        string name = Str.LocalizedStr("UI_String", member.Name);

                        if(member.Name == "moveSpeed"){
                            float val = System.Convert.ToSingle(member.GetValue(stat));
                            if(val==0f) continue;
                            
                            if(val>0) conExpl += name+" <color=#00FF00>+"+(val) + "</color> ";
                            else conExpl += name+" <color=#FF0000>"+(val) + "</color> ";
                        }
                        else if(member.GetValue(stat) is Int64){
                            long val = System.Convert.ToInt64(member.GetValue(stat));
                            if(val==0) continue;

                            if(val>0) conExpl += name+" <color=#00FF00>+"+val+"</color> ";
                            else conExpl += name+" <color=#FF0000>"+val+"</color> ";
                        }
                        else if(member.GetValue(stat) is Int32){
                            int val = System.Convert.ToInt32(member.GetValue(stat));
                            if(val==0) continue;

                            if(val>0) conExpl += name+" <color=#00FF00>+"+val+"</color> ";
                            else conExpl += name+" <color=#FF0000>"+val+"</color> ";
                        }
                        else if(member.GetValue(stat) is Single){
                            float val = System.Convert.ToSingle(member.GetValue(stat));
                            if(val==0f) continue;
                            
                            if(val>0) conExpl += name+" <color=#00FF00>+"+(val*100).ToString("F2") + "%</color> ";
                            else conExpl += name+" <color=#FF0000>"+(val*100).ToString("F2") + "%</color> ";
                        }
                    }


                    conExpl += "\n";
                }

                this.conditionExplain.text = conExpl;


                this.equipButton.GetComponent<ActiveEquipButton>().activeNo = this.activeNo;

                this.upgradeButton.GetComponent<ActiveUpgradeButton>().activeNo = this.activeNo;


                if(Global.data.active[this.activeNo].count<=0){
                    equipButton.SetActive(false);
                    upgradeButton.SetActive(false);
                    nothave.gameObject.SetActive(true);
                }
                
                
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
       
        
    }

}
