using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField]
    private int speed = 250;
    [SerializeField]
    private bool random = false;
    // Start is called before the first frame update
    void Start()
    {
        if(random){
            speed = Random.Range(0,speed);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        this.transform.Rotate(0,0,-Time.deltaTime*speed);
    }
}
