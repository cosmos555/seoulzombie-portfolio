using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastingBar : MonoBehaviour
{
    public float prog=0f;
    private float _prog=0f;
    [SerializeField]
    private GameObject bar;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(prog!=_prog){
            _prog = prog;
            var scale = bar.transform.localScale;
            scale.x = 0.05f*_prog;
            bar.transform.localScale = scale;
            
        }
        if(prog>=1){
            gameObject.SetActive(false);
        }
    }
}