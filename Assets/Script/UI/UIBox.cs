using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIBox : MonoBehaviour
{
    // Start is called before the first frame update
    public int value;
    private int _value;

    public GameObject text;

    void Start()
    {
       
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(value!=_value){
            int dist = value-_value;
            if(dist/10 != 0) dist = dist/10;
            _value += dist;
        }


        this.text.GetComponent<Text>().text = _value.ToString("#,#0");
    }
}
