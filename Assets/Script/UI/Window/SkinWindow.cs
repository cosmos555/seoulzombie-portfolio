using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinWindow : Window
{
    public GameObject scrollView;
    public GameObject itemPrefab;

    [SerializeField]
    private GameObject empty;

    private List<int> noList;
    private List<int> indexList; 

    private List<StuffButton> items; //private는 리스트가 좀 다름? 뭐임?
    
    // Start is called before the first frame update
    void Start()
    {
        items = new List<StuffButton>();

        noList = new List<int>();
        indexList = new List<int>();


        DB_Skin.ForEachEntity(
            entity => 
            {
                GameObject item = Instantiate(this.itemPrefab);
                item.transform.SetParent(this.scrollView.transform);
                Stuff stuff = new Stuff();
                stuff.type = "skin";
                stuff.value = entity.no;
                stuff.count = 0;
                stuff.upgrade = 0;
                StuffButton stuffButton = item.GetComponent<StuffButton>();
                stuffButton.stuff = stuff;
                stuffButton.PopupParent = this.transform;
                item.transform.localScale = new Vector3(1f,1f,1f);
                items.Add(stuffButton);

                noList.Add(entity.no);
                indexList.Add(entity.no);

            }
        );

        //오더링
        for(int y=0;y<indexList.Count;y++){
            for(int x=0;x<y;x++){
                if(indexList[x]>indexList[y]){
                    int temp = indexList[x];
                    indexList[x] = indexList[y];
                    indexList[y] = temp;
                    temp = noList[x];
                    noList[x] = noList[y];
                    noList[y] = temp;
                }
            }
        }
        foreach(int no in noList){
            items[no].transform.SetAsLastSibling();
        }
    }


    // Update is called once per frame
    void OnGUI()
    {
        this.RefreshInventory();
        
    }

   
    void RefreshInventory(){
        int i = 0;
        int count = 0;
        foreach(SkinDC item in Global.data.skin){
            if(item.count>0){
                if(this.tap!="all"){
                    if(DB_Skin.Entity(i).type == this.tap){
                        if(!items[i].gameObject.activeSelf) items[i].gameObject.SetActive(true);
                        count++;
                    }
                    else{
                        if(items[i].gameObject.activeSelf) items[i].gameObject.SetActive(false);
                    }
                }
                else{
                    if(!items[i].gameObject.activeSelf) items[i].gameObject.SetActive(true);
                    count++;
                } 
                
            }else{
                if(items[i].gameObject.activeSelf) items[i].gameObject.SetActive(false);
            }
            i++;
        }

        if(count==0)
            this.empty.SetActive(true);
        else
            this.empty.SetActive(false);
        
    }
}
