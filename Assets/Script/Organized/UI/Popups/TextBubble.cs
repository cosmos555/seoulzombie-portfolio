using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class TextBubble : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro text;
    [SerializeField]
    private RectTransform textRect;
    [SerializeField]
    private GameObject bubble;
    // Start is called before the first frame update
    void Start()
    {
        this.transform.localPosition = new Vector3(0f,1.3f,-200f);
    }

    public void SetText(string text){
        this.text.text = text;
        
        this.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
            this.transform.DOScale(new Vector3(1f,1f,1f),0.2f).SetEase(Ease.OutElastic).OnComplete(()=>{
                this.transform.DOScale(new Vector3(0.95f,0.95f,0.95f),3f).OnComplete(()=>{
                    Destroy(this.gameObject);
                });
            });
        });
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        this.bubble.transform.localScale = new Vector3(this.textRect.sizeDelta.x,this.textRect.sizeDelta.y,1f);
    }
}
