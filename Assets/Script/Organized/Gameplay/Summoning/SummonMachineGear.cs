using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonMachineGear : MonoBehaviour
{
    
    [SerializeField]
    private GameObject gear1,gear2;
    
    public bool spin = false;
    public float speed = 100f;
    private float _speed = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(this.spin){
            
            if(_speed<speed) _speed += 1f;
        }
        else{
            if(_speed>0f) _speed *= 0.95f;
        }

        if(_speed>0f){
            gear1.transform.Rotate (0f, 0f, 24f * _speed * Time.deltaTime);
            gear2.transform.Rotate (0f, 0f, -12f * _speed * Time.deltaTime);
        }
    }

    void Spin(bool value){
        this.spin = value;
    }
}
