using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SkillWindow : Window
{
    [SerializeField]
    private GameObject skillPrefab,passiveLinePrefab,passiveCoverPrefab;

    [SerializeField]
    private Toggle viewAllToggle;

    private List<StuffButton> skills = new List<StuffButton>(); //private는 리스트가 좀 다름? 뭐임?

    private List<PassiveButton> passiveSkills = new List<PassiveButton>();
    public List<PassiveButton> PassiveSkills{
        get{
            return passiveSkills;
        }
    } 

    [SerializeField]
    private GameObject activeView,passiveView,activeContent,passiveContent;

    private RectTransform rect;
    private float passiveContentWidth = 0f;
    private float passiveContentHeight = 0f;

    private RectTransform UIRect;

    private bool viewAll = false;
    public bool ViewAll{
        set{
            viewAll = value;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        this.rect = passiveContent.GetComponent<RectTransform>();
        this.UIRect = Global.controller.GetComponent<RectTransform>();

        int vMargin = 20;
        int hTerm = 60;
        int vTerm = 120;
        int width = 200;
        int height = 200;
        int y=0;

        passiveContentWidth = ((width+hTerm) * 5);
        this.TapRefresh();

        //액티브 깔기
        DB_Active.ForEachEntity(
            entity => 
            {
                if(entity.open){
                    GameObject skill = Instantiate(this.skillPrefab);
                    skill.transform.SetParent(this.activeContent.transform);
                    Stuff stuff = new Stuff();
                    stuff.type = "active";
                    stuff.value = entity.no;
                    stuff.count = 0;
                    stuff.upgrade = 0;
                    StuffButton stuffButton = skill.GetComponent<StuffButton>();
                    stuffButton.PopupParent = this.transform;
                    stuffButton.stuff = stuff;
                    skill.transform.localScale = new Vector3(1f,1f,1f);
                    skill.transform.SetAsFirstSibling();
                    skills.Add(stuffButton);
                }
            }
        );

        //패시브 깔기
        
        
        DB_Passive.ForEachEntity(
            entity =>
            {
                if(entity.open){
                    
                    GameObject skill = Instantiate(Global.controller.prefabList["PassiveButton"], new Vector3(0f,0f,0f), Quaternion.identity, this.passiveContent.transform);
                    Stuff stuff = new Stuff();
                    stuff.type = "passive";
                    stuff.value = entity.no;
                    stuff.count = 0;
                    stuff.upgrade = 0;
                    PassiveButton passiveButton = skill.GetComponent<PassiveButton>();
                    passiveButton.PopupParent = this.transform;
                    passiveButton.stuff = stuff;
                    RectTransform skillRect = skill.GetComponent<RectTransform>();
                    skillRect.anchoredPosition = new Vector2(entity.x*(width+hTerm),-entity.y*(height+vTerm)-(height/2+vMargin));
                    skill.transform.SetAsLastSibling();
                    passiveButton.Line = new List<UnityEngine.UI.Extensions.UILineRenderer>();
                    passiveButton.SkillWindow = this;
                    passiveSkills.Add(passiveButton);
                    y = entity.y;

                    if(entity.relative != null){
                        foreach(int pn in entity.relative){
                            
                            GameObject line = Instantiate(this.passiveLinePrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.passiveContent.transform);
                            
                            line.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
                            line.transform.SetAsFirstSibling();

                            UnityEngine.UI.Extensions.UILineRenderer lineRenderer = line.GetComponent<UnityEngine.UI.Extensions.UILineRenderer>();

                            lineRenderer.Points[0] = new Vector2(skillRect.anchoredPosition.x,skillRect.anchoredPosition.y);
                            DB_Passive rPassive = DB_Passive.Entity(pn);
                            lineRenderer.Points[1] = new Vector2(rPassive.x*(width+hTerm),-rPassive.y*(height+vTerm)-(height/2+vMargin));

                            lineRenderer.LineThickness = 10f;
                            passiveButton.Line.Add(lineRenderer);
                        }
                    }
                    
                }
            }
        );
        
        passiveContentHeight = ((height+vTerm) * (y+1))+vMargin;
        this.TapRefresh();

        for(int l=0;l<y+1;l++){
            GameObject cover = Instantiate(this.passiveCoverPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.passiveContent.transform);
            cover.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,-l*(height+vTerm)-(height/2+vMargin));
            cover.GetComponent<PassiveCover>().Level = (l+1)*l*5;
        }
        

    }


    // Update is called once per frame
    void OnGUI()
    {
        this.Refresh();
    }
    
    public void SetViewAll(){
        viewAll = viewAllToggle.isOn;
        viewAllToggle.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
            viewAllToggle.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                
            });
        });
    }

    protected override void TapRefresh(){
        if(this.tap == "active"){
            this.activeView.SetActive(true);
            this.passiveView.SetActive(false);
        }
        else if(this.tap == "passive"){
            this.activeView.SetActive(false);
            this.passiveView.SetActive(true);
        }
    } 
    public void RefreshAll(string type){
        if(type=="passive"){
            passiveSkills.ForEach(
                passive => {
                    passive.NeedRefresh = true;
                }
            );
        }
    }
    void Refresh(){

        if("active" == this.tap){
            
            int i =0;
            foreach(ActiveDC active in Global.data.active){

                if(active.count>0 || viewAll){
                    StuffButton stuff = skills[i];
            
                    if(!stuff.gameObject.activeSelf) stuff.gameObject.SetActive(true);
                    
                }else{
                    if(skills[i].gameObject.activeSelf) skills[i].gameObject.SetActive(false);
                }
                i++;
            }
        }
        if(this.tap == "passive"){
            //크기 조정
            if(this.UIRect.rect.width/2f-20f > passiveContentWidth)
            {
                rect.sizeDelta = new Vector2(this.UIRect.rect.width/2f-20f,passiveContentHeight);
            }
            else
                rect.sizeDelta = new Vector2(passiveContentWidth,passiveContentHeight);
            
        }
    }
}
