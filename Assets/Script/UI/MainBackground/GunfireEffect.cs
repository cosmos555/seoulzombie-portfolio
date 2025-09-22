using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GunfireEffect : MonoBehaviour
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
        transform.DOScale(new Vector3(0.9f,0.9f,0.9f),time).OnComplete(()=>{
            transform.DOScale(new Vector3(1f,1f,1f),1f).OnComplete(()=>{
                this.Do();
            });
        });
    }

    
}
