using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SimpleRotate : MonoBehaviour
{
    [SerializeField]
    private float time = 10f;
    [SerializeField]
    private Vector3 angle;
    // Start is called before the first frame update
    void Start()
    {
        this.Do();
    }

    // Update is called once per frame
    void OnGUI()
    {
        
    }

    void Do(){
        transform.DORotate(angle,time).OnComplete(()=>{
            transform.DORotate(new Vector3(0f,0f,0f),time).OnComplete(()=>{
                this.Do();
            });
        });
    }
}
