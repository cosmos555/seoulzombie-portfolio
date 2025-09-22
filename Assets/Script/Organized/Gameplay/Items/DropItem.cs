using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DropItem : Drop
{
    public int itemNo = 0;
    
    
    private DB_Item item;
    

    // Start is called before the first frame update
    void Start()
    {
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        Init();

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Init(){
        base.Start();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        float now = Time.time;
        if(!start){
            if(now - birthTime > delay)
            {

                item = DB_Item.Entity(itemNo);
                if(item!=null){
                    this.image.GetComponent<SpriteRenderer>().sprite = Global.data.itemIcon.row[item.icon].img[Global.data.Gender()];
                }
                else Destroy(this.gameObject);
                
                Vector3 pos = transform.position;

                transform.DOMove(new Vector3(pos.x+Random.Range(-40f,40f),pos.y+Random.Range(-40f,40f),pos.z),0.8f).SetEase(Ease.OutQuart).OnComplete(()=>{
                    
                });
                image.transform.localPosition = new Vector3(0f,40f,0f);
                this.image.transform.DOLocalMove(new Vector3(0f,10f,0f),0.8f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    
                });
                start = true;
            }
        }
        else {
            base.FixedUpdate();
        }
    }
    public override void Obtain(){
        string name = Str.LocalizedStr("ItemName",item.name);

        SmallNotice n = Global.controller.SmallNotice("get_item",new[] {new{name=name}});

        Global.controller.InventoryButton.transform.transform.DOScale(1.4f,0f).OnComplete(()=>{
            Global.controller.InventoryButton.transform.transform.DOScale(1.2f,0.6f).SetEase(Ease.OutElastic).OnComplete(()=>{
                
            });
        });
        Global.data.QuestCheckByNo(1);
        
        Global.data.SaveDicAdd("item");
        
        if(poolName != "") Global.poolManager.ReturnObject(poolName,gameObject);
        else Destroy(gameObject);
    }
    public override void Acquired(Collider2D other){
        if(start){
            if (other.gameObject.tag == "Player" || other.gameObject.tag == "Minion"){
                if(!eaten){
                    eaten = true;

                    Global.data.PlayerGetItem(itemNo);

                    Global.soundManager.Play(soundName);


                    var UI_Element = Global.controller.InventoryButton.transform.position;
                    
                    
                    var screenToWorldPosition = Camera.main.ScreenToWorldPoint(UI_Element);
    
                    
                    transform.DOMove(other.gameObject.transform.position,0.4f).SetEase(Ease.InBack).OnComplete(()=>{
                        
                        transform.DOMove(screenToWorldPosition,0.4f).OnComplete(()=>{

                            this.Obtain();
                        });
                    });

                    shadow.DOFade(0,0.4f);
                    

                }
            }
        }
    }
    void OnTriggerStay2D(Collider2D other){
        if(!Global.controller.SleepMode) Acquired(other);
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
        if(!Global.controller.SleepMode) Acquired(other);
    }
    
}
