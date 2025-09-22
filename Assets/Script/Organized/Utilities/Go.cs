using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Go : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    private float bounceTime = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time * 1000;
        if(now - this.bounceTime >= 1000) {
            this.obj.transform.localPosition = new Vector3(-10f,0f,0f);
            this.bounceTime = now;
        } else {
            float prog = (now - this.bounceTime) / 1000;

            prog = EasingFunctions.callName("easeOutElastic",-10f,0f,prog);

            this.obj.transform.localPosition = new Vector3(prog,0f,0f);
        }
    }
    public void OnOff(bool on){
        this.obj.SetActive(on);
    }
}
