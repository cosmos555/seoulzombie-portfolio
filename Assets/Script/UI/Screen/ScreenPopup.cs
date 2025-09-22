using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ScreenPopup : MonoBehaviour
{
    
    [SerializeField]
    private GameObject body;

    private bool active;
    void Start()
    {
        if(body==null){
            body = gameObject;
        }
        active = this.gameObject.activeSelf;
    }
  
    void OnGUI()
    {
        if(active != this.gameObject.activeSelf){
            if(this.gameObject.activeSelf){
                OnEnable();
            }
            active = this.gameObject.activeSelf;
        }
    }

    protected virtual void OnEnable()
    {
        if(body==null){
            body = gameObject;
        }
        this.body.transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
            this.body.transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                
            });
        });
    }

}
