using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class JustBounce : MonoBehaviour
{
    [SerializeField]
    private float strength = 1f;

    private Vector3 origin;
    private Vector3 target;
    // Start is called before the first frame update
    void Start()
    {
        origin = transform.localPosition;
        target = origin + new Vector3(0f,strength,0f);
        this.Do();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Do(){
        transform.DOLocalMove(target,0.2f).OnComplete(()=>{
            transform.DOLocalMove(origin,0.2f).OnComplete(()=>{
                this.Do();
            });
        });
    }
}
