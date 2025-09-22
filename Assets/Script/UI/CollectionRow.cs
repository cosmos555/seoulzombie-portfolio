using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class CollectionRow : MonoBehaviour
{
    

    [SerializeField]
    private CollectionButton button;
    public CollectionButton Button{
        get{
            return button;
        }
    }

    [SerializeField]
    private int collectionNo;
    public int CollectionNo{
        set{
            collectionNo = value;
        }
        get{
            return collectionNo;
        }
    }

    private bool canComplete = false;
    

    [SerializeField]
    private Transform collectionParent,rewardParent;

    [SerializeField]
    private LocalizeStringEvent questTitle,typeText;

    [SerializeField]
    private Image typeImage;

    [SerializeField]
    private GameObject complete,stuffPrefab;

    private List<StuffButton> collectionStuff,rewardStuff;
    public List<StuffButton> CollectionStuff{
        get{return collectionStuff;}
    }
    public List<StuffButton> RewardStuff{
        get{return rewardStuff;}
    }


    private DB_Collection collection;
    public DB_Collection Collection{
        get{return collection;}
    }
    void Start()
    {
        collection = DB_Collection.Entity(collectionNo);


        button.CollectionNo = collectionNo;

        collectionStuff = new List<StuffButton>();
        rewardStuff = new List<StuffButton>();


        typeText.StringReference.SetReference("UI_String", collection.type);
        typeText.RefreshString();

        if(collection.type == "skin") typeImage.color = new Color32(138,0,173,255);

        if(collection.collection1 != -1){
            StuffButton stuff = Instantiate(this.stuffPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.collectionParent).GetComponent<StuffButton>();

            stuff.stuff.type = "item";
            stuff.stuff.value = collection.collection1;
            stuff.MaxCount = collection.collection1Count;
            stuff.Collection = true;
            stuff.BoxSize = 120;

            collectionStuff.Add(stuff);
        }
        if(collection.collection2 != -1){
            StuffButton stuff = Instantiate(this.stuffPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.collectionParent).GetComponent<StuffButton>();

            stuff.stuff.type = "item";
            stuff.stuff.value = collection.collection2;
            stuff.MaxCount = collection.collection2Count;
            stuff.Collection = true;
            stuff.BoxSize = 120;

            collectionStuff.Add(stuff);
        }
        if(collection.collection3 != -1){
            StuffButton stuff = Instantiate(this.stuffPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.collectionParent).GetComponent<StuffButton>();

            stuff.stuff.type = "item";
            stuff.stuff.value = collection.collection3;
            stuff.MaxCount = collection.collection3Count;
            stuff.Collection = true;
            stuff.BoxSize = 120;

            collectionStuff.Add(stuff);
        }
        if(collection.collection4 != -1){
            StuffButton stuff = Instantiate(this.stuffPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.collectionParent).GetComponent<StuffButton>();

            stuff.stuff.type = "item";
            stuff.stuff.value = collection.collection4;
            stuff.MaxCount = collection.collection4Count;
            stuff.Collection = true;
            stuff.BoxSize = 120;

            collectionStuff.Add(stuff);
        }


        //스킨 8A00AD

    }
    public void Reset(){
        this.canComplete = false;
        this.transform.SetAsLastSibling();
    }

    void OnGUI(){

        if(Global.data.collection[collectionNo].isComplete){
            if(!complete.activeSelf) {
                complete.SetActive(true);
                this.transform.SetAsLastSibling();
            }
        }
        else{
            if(complete.activeSelf) complete.SetActive(false);
            
            bool confirm = true;
            if(collection.type == "skin"){
                if(collection.collection1 != -1){
                    if(Global.data.item[collection.collection1].count-1 < collection.collection1Count) confirm = false;
                }
                if(collection.collection2 != -1){
                    if(Global.data.item[collection.collection2].count-1 < collection.collection2Count) confirm = false;
                }
                if(collection.collection3 != -1){
                    if(Global.data.item[collection.collection3].count-1 < collection.collection3Count) confirm = false;
                }
                if(collection.collection4 != -1){
                    if(Global.data.item[collection.collection4].count-1 < collection.collection4Count) confirm = false;
                }

                if(confirm){
                    button.SetColor(true);
                    if(!canComplete){
                        canComplete = true;
                        this.transform.SetAsFirstSibling();
                    }
                }
                else{
                    button.SetColor(false);
                }
            }
            else{
                
            }

        }
        

    }
  
}
