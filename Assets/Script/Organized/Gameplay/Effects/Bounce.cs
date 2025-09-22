using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Bounce : MonoBehaviour
{
    [SerializeField]
    private float term = 1f;
    [SerializeField]
    private float speed = 0.3f;
    [SerializeField]
    private float power = 1.1f;

    private float time = 0f;
    private float defaultScale;
    private float bounceScale;
    // Start is called before the first frame update
    void Start()
    {
        defaultScale = transform.localScale.x;
        bounceScale = defaultScale * power;

        if(speed>term){
            speed = term;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time;
        float prog = (now-time)/term;

        if(prog>=1f){
            time = now;
            prog = 0f;
            transform.DOScale(new Vector3(bounceScale,bounceScale,bounceScale),0f).OnComplete(()=>{
                transform.DOScale(new Vector3(defaultScale,defaultScale,defaultScale),speed).SetEase(Ease.OutBounce).OnComplete(()=>{
                   
                });

            });
        }
    }
}
