using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class NetworkLoadWindow : MonoBehaviour
{
    [SerializeField]
    private GameObject loadIcon;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Appear(){
        this.gameObject.SetActive(true);
        loadIcon.transform.DOScale(new Vector3(0f,0f,0f),0f);
        loadIcon.transform.DOScale(new Vector3(1f,1f,1f),0.5f).SetEase(Ease.OutBack);
    }
    
    public void Disappear(){
        loadIcon.transform.DOScale(new Vector3(0f,0f,0f),0.5f).SetEase(Ease.InBack).OnComplete(()=>{
            this.gameObject.SetActive(false);
        });
    }
}
