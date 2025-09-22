using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class JustPunchUI : MonoBehaviour
{
    [SerializeField]
    private float duration = 1f;

    // Start is called before the first frame update
    void Start()
    {
        this.Do();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Do(){
        transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),duration,0,0f).OnComplete(()=>{
            this.Do();
        });
    }
}
