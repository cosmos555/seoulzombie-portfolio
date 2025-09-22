using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalLight : MonoBehaviour
{

    public float maxIntensity = 1f;
    public float minIntensity = 0.8f;
    public int term = 1000;


    private UnityEngine.Rendering.Universal.Light2D light;
    public float intensity = 0.8f;
    private float _intensity = 0.8f;
    private float tick = 0;
    private float move = 0f;

    // Start is called before the first frame update
    void Start()
    {
        this.light = GetComponent<UnityEngine.Rendering.Universal.Light2D>() ;
        this.tick = Time.time * 1000;

    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time * 1000;

        if(now - this.tick > this.term){
            this._intensity = Random.Range(this.minIntensity,this.maxIntensity);
            this.tick = now;

            this.move = (this._intensity - this.intensity)/(this.term);
        }

        this.intensity += this.move*(Time.deltaTime*1000);
        this.light.intensity = this.intensity;
    }
}
