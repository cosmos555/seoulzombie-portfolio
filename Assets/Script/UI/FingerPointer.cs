using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FingerPointer : MonoBehaviour
{
    [SerializeField]
    private RectTransform finger;

    private string poolName = "";
    private int tutorial = 0;

    public int order;

    private float yoyoTime = 0f;

    private RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;


        if(this.poolName != ""){
            gameObject.SetActive(false);
        }

        rectTransform = GetComponent<RectTransform>();
    }

    public void Init(int tutorialNo){
        this.tutorial = tutorialNo;
        this.yoyoTime = 0f;

        
        this.GetComponent<Canvas>().sortingOrder = order+1;
        this.transform.localScale = new Vector3(1f,1f,1f);
        this.transform.rotation = Quaternion.Euler(0f,0f,0f);
        
    }

    // Update is called once per frame
    void OnGUI()
    {
        float now = Time.time;
        if(now - yoyoTime > 2f){
            finger.DOAnchorPosY(-136f,1f).SetEase(Ease.InOutSine).OnComplete(()=>{
                finger.DOAnchorPosY(-86f,1f).SetEase(Ease.OutQuart);
            });

          
            yoyoTime = now;
        }
        if(this.tutorial != Global.data.wealth.tutorial){
            EndObject();
        }
    }

    public void EndObject(){
        if(poolName!="")
            Global.poolManager.ReturnObject(poolName,gameObject);
        else
            Destroy(gameObject);
    }
}
