using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RadioScript : MonoBehaviour
{
    [SerializeField]
    private int value;
    public int Value{
        get{
            return value;
        }
    }
    [SerializeField]
    private RadioGroupScript group;

    [SerializeField]
    private int level=0;
    public int Level{
        get{
            return level;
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

    public void RadioClick(bool on){
        if(on){
            if(group!=null){
                group.SetValue(value);
            }
            transform.DOScale(new Vector3(0.9f,0.9f,0.9f),0f).OnComplete(()=>{
                transform.DOScale(new Vector3(1f,1f,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
                    
                });
            });
        }
    }
}