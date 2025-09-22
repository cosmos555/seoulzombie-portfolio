using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class WaveCounter : MonoBehaviour
{

    [SerializeField]
    private Text text,countText;


    private int count = 0;


    private void Start()
    {
       
    }

    public void SetCount(int cnt){
        if(cnt!=count){
            countText.text = cnt%20 + "/20";
            count = cnt;
        }
    }

    public void SetWave(int number){
        
        text.text = ""+number;

        transform.DOScale(new Vector3(1.2f,1.2f,1.2f),0f).OnComplete(()=>{
            transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
               
            });

        });
    }
 


}
