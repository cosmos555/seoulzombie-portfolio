using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Aim : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro text;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float meter = Global.player.TargetDistance/50f;
        if(meter<=100f)
            text.text = meter.ToString("F2")+"M";
        else
            text.text = "";
        
        
    }
}