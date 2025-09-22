using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BI : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        this.pop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void pop(){
        
        transform.DOScale(new Vector3(0.52f,0.52f,0.52f),1f).SetEase(Ease.OutBounce).OnComplete(()=>{
            transform.DOScale(new Vector3(0.52f,0.52f,0.52f),1f).OnComplete(()=>{
                transform.DOScale(new Vector3(0.5f,0.5f,0.5f),2f).OnComplete(()=>{
                    this.pop();
                });
            });
        });
    }
}
