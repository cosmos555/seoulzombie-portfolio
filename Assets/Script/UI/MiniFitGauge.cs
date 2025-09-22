using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;

public class MiniFitGauge : MonoBehaviour
{
    [SerializeField]
    private RectTransform bar,rt;
    [SerializeField]
    private float value = 0f;
    public float Value{
        get{
            return value;
        }
        set{
            this.value = value;
        }
    }
    private float _value = -1f;

    void Start()
    {
    }
    // Update is called once per frame
    void OnGUI()
    {
        if(value!=_value){
            ///bar.rect.width
            bar.offsetMax = new Vector2(-(rt.rect.width*(1-value)),0);
            _value = value;
        }
    }

    
}
