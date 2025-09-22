using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Coin : Drop
{
    public int price=10;
    
    
    // Start is called before the first frame update
    void Start()
    {
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Init(){
        base.Start();
        price += Mathf.RoundToInt(price * Global.player.rStat.goldInc);


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float now = Time.time;
        if(!start){
            if(now - birthTime > delay)
            {
                color = this.image.GetComponent<SpriteRenderer>().color;

                Vector3 pos = transform.position;
                transform.DOMove(new Vector3(pos.x+Random.Range(-40f,40f),pos.y+Random.Range(-40f,40f),pos.z),0.8f).SetEase(Ease.OutQuart).OnComplete(()=>{
                    
                });
                image.transform.localPosition = new Vector3(0f,40f,0f);
                this.image.transform.DOLocalMove(new Vector3(0f,5f,0f),0.8f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    
                });
                start = true;
            }
        }
        else{
            base.FixedUpdate();
        }
    }
    public override void Obtain(){
        Global.data.PlayerGetWealth(1,price,false);

        if(poolName != "") Global.poolManager.ReturnObject(poolName,gameObject);
        else Destroy(gameObject);
    }
    public override void Acquired(Collider2D other){
        if(start){
            if (other.gameObject.tag == "Player" || other.gameObject.tag == "Minion"){
                if(!eaten){
                    eaten = true;

                    if(price>1){
                        if(Global.data.goldTxtOn==1){
                            GameObject dmgTxt = Global.poolManager.GetObject("GoldText");
                            DamageText dmgTxtScript = dmgTxt.GetComponent<DamageText>();
                            dmgTxtScript.damage = price;
                            dmgTxt.transform.position = transform.position;
                            dmgTxtScript.Init();
                        }
                    }

                    Global.soundManager.Play(soundName);

                    
                    var UI_Element = Global.controller.GoldBox.Icon.transform.position;
                    
                    
                    transform.DOMove(other.gameObject.transform.position,0.4f).SetEase(Ease.InBack).OnComplete(()=>{
                        var screenToWorldPosition = Camera.main.ScreenToWorldPoint(UI_Element);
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
