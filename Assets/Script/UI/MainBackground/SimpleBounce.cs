using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SimpleBounce : MonoBehaviour
{
    [SerializeField]
    private float time = 10f;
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
        transform.DOScale(new Vector3(1.1f,1.1f,1.1f),time).OnComplete(()=>{
            transform.DOScale(new Vector3(1f,1f,1f),time).OnComplete(()=>{
                this.Do();
            });
        });
    }
}
