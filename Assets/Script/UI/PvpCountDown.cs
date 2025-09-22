using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class PvpCountDown : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    
    public delegate void func();
    void Start()
    {
        
    }

  
    void OnGUI()
    {
       
        
    }

    public void StartCountDown(func callback){
        text.text = "3";
        text.transform.localScale = Vector3.one;
        text.transform.DOScale(1.5f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
            text.transform.DOScale(1f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                text.text = "2";
                text.transform.localScale = Vector3.one;
                text.transform.DOScale(1.5f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                    text.transform.DOScale(1f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                        text.text = "1";
                        text.transform.localScale = Vector3.one;
                        text.transform.DOScale(1.5f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                            text.transform.DOScale(1f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                                text.text = "Fight!";
                                text.transform.localScale = Vector3.one;
                                text.transform.DOScale(1.5f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                                    text.transform.DOScale(1f,0.5f).SetEase(Ease.OutBack).OnComplete(()=>{
                                        if(callback!=null) callback();
                                    });
                                });
                            });
                        });
                    });
                });
            });
        });
    }
}