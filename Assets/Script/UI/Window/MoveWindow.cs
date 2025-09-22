using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class MoveWindow : MonoBehaviour
{
    public GameObject leftContent;
    public GameObject rightContent;
    public GameObject groupView;
    public GameObject group;
    public int groupIdx=1;

    public GameObject mapButton;
    
    private GameObject[] groupList;
    private int groupCount=0;
    private int selectedGroupIdx=0;
    private int selectedMapNo = 0;

    private Data data;
    private Info info;

    [SerializeField]
    private LocalizeStringEvent actnameText;
    [SerializeField]
    private Image actImage;


    // Start is called before the first frame update
    void Start()
    {

        //이동 버튼 생성
        DB_MapGroup.ForEachEntity(
        group => 
            {
                

                if(group.open){
                    groupCount++;
                    GameObject g = Instantiate(this.group, groupView.transform.position, Quaternion.identity);

                    g.transform.parent = groupView.transform;
                    g.transform.localScale = new Vector3(1, 1, 1);
                    g.transform.localPosition = new Vector3(groupCount*600,0,0);
                    g.GetComponent<GroupImage>().groupNo = group.no;
                    g.GetComponent<GroupImage>().name = group.name;
                }
            }
        );
        
    }

    // Update is called once per frame
    void Update()
    {
        if(this.groupIdx < 1) this.groupIdx = 1;
        else if(this.groupIdx > groupCount) this.groupIdx = groupCount;
        
        float dist = ((this.groupIdx) * -600) - this.groupView.GetComponent<RectTransform>().anchoredPosition.x;
        this.groupView.GetComponent<RectTransform>().anchoredPosition = new Vector3(this.groupView.GetComponent<RectTransform>().anchoredPosition.x + dist/10 ,this.groupView.GetComponent<RectTransform>().anchoredPosition.y);

        if(selectedGroupIdx!=groupIdx)
        {
            selectedGroupIdx = groupIdx;
            SetMapList(selectedGroupIdx);
            
        }
    }

    public void Reposition(){
        int mapNo=0;
        for(int i=0;i<Global.data.map.Count;i++){
            if(!Global.data.map[i].open)
                break;
            mapNo = Global.data.map[i].no;
        }
        groupIdx = DB_Map.Entity(mapNo).mapGroup;
        selectedMapNo = mapNo;
        selectedGroupIdx = groupIdx;
        SetMapList(selectedGroupIdx);
    }

    void SetMapList(int group){
        foreach (Transform child in this.rightContent.transform) {
            GameObject.Destroy(child.gameObject);
        }
        DB_MapGroup mapGroup = DB_MapGroup.Entity(group);
        string groupName = mapGroup.name;
        DB_Act act = DB_Act.Entity(mapGroup.act);

        actnameText.StringReference.SetReference("ActName", act.no.ToString());
        actnameText.RefreshString();

        actImage.sprite = act.img;
        actImage.color = act.color;
        
        int cnt = 0;
        int y = 0;
        DB_Map.ForEachEntity(
        map => 
            {
                if(map.open){
                    if(map.mapGroup == group){
                        GameObject g = Instantiate(this.mapButton, rightContent.transform.position, Quaternion.identity);

                        g.transform.parent = rightContent.transform;
                        g.transform.localScale = new Vector3(1, 1, 1);
                        g.GetComponent<RectTransform>().anchoredPosition = new Vector3(600,-((cnt*200+200)),0);
                        MoveMapButton mButton = g.GetComponent<MoveMapButton>();
                        mButton.name = groupName;
                        mButton.mapNo = map.no;
                        mButton.no = cnt+1;

                        if(map.no == selectedMapNo) {
                            y = cnt;
                        }
                        cnt++;
                    }
                    
                }
            }
        );


        RectTransform rt = (RectTransform)rightContent.transform;
        if(cnt>=7){
            rt.sizeDelta = new Vector2(0,(cnt-6)*200);
        }
        else{
            rt.sizeDelta = new Vector2(0,0);
        }
        rt.anchoredPosition = new Vector2(0,y*170);

        selectedMapNo=0;
    }
}
