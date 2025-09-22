using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SimpleImageGlitter : MonoBehaviour
{
    [SerializeField]
    private float term = 1f,blink = 0.1f,tick=0f;

    [SerializeField]
    private Image image;

    private bool on = false;

    [SerializeField]
    private Color color1,color2;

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
        image.DOColor(color1,term).OnComplete(()=>{
            image.DOColor(color2,blink).OnComplete(()=>{
                this.Do();
            });
        });
    }

}
