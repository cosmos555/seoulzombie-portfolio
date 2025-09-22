using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class SmallExplain : MonoBehaviour,IPointerClickHandler
{
    [SerializeField]
    private string content;
    public string Content{
        get{
            return this.content;
        }
        set{
            this.content = value;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        Global.controller.SmallExplainPopup(pointerEventData.position,this.content);
        this.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
            this.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                
            });
        });
    }
}
