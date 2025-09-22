using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Popup : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    protected GameObject body;
    [SerializeField]
    private string appearType = "popup";

    [SerializeField]
    private bool notDestroy = false;

    [SerializeField]
    private Image emphasisCover;

    protected RectTransform rt;

    protected void Start()
    {
        if(body==null) body = this.gameObject;
        rt = this.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(0f,0f);

        if(appearType=="popup")
        {
            body.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
                body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    StartEnd();
                });
            });
        }
        if(appearType=="light"){
            body.transform.DOScale(new Vector3(1f,0f,1f),0f).OnComplete(()=>{
                body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutElastic).OnComplete(()=>{
                    StartEnd();
                });
            });
        }
        else{
            StartEnd();
        }
        
    }

    protected virtual void StartEnd(){}

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Appear(){
        if(body==null) body = this.gameObject;
        this.gameObject.SetActive(true);
        if(appearType=="popup")
        {
            body.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
                body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce);
            });
        }
        else if(appearType=="light"){
            body.transform.DOScale(new Vector3(1f,0f,1f),0f).OnComplete(()=>{
                body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutElastic);
            });
        }
        else{
            body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutElastic);
        }
    }
    
    public void Emphasis(){
        body.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
            body.transform.DOScale(new Vector3(1f,1f,1f),0.2f).SetEase(Ease.OutBounce);
        });

        if(emphasisCover!=null){
            emphasisCover.color = new Color(1f,1f,1f,1f);
            emphasisCover.DOColor(new Color(1f,1f,1f,0f),0.2f).OnComplete(()=>{
            });
        }
        
    }

    public virtual void Quit(){
        if(body==null) body = this.gameObject;
        
        if(appearType=="popup")
        {
            body.transform.DOScale(new Vector3(0.1f,0.1f,0.1f),0.1f).SetEase(Ease.InBack).OnComplete(()=>{
                if(notDestroy) gameObject.SetActive(false);
                else Destroy(gameObject);
            });
        }
        else if(appearType=="light"){
            body.transform.DOScale(new Vector3(1f,0f,1f),0.1f).SetEase(Ease.InBack).OnComplete(()=>{
                if(notDestroy) gameObject.SetActive(false);
                else Destroy(gameObject);
            });
        }
        else{
            if(notDestroy) gameObject.SetActive(false);
            else Destroy(gameObject);
        }
        
    }
}
