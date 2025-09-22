using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeVisual : MonoBehaviour
{
    
    [SerializeField]
    protected GameObject[] visuals;
    [SerializeField]
    protected string[] types;

    protected float rate,birthTime;
    
    protected float usingTime;
    public float UsingTime{
        get{
            return usingTime;
        }
        set{
            usingTime = value;
        }
    }

    private Actor owner;
    public Actor Owner{
        get{
            return owner;
        }
        set{
            owner = value;
        }
    }


    // Start is called before the first frame update
    void Start()
    {
       birthTime = Time.time * 1000;
       this.Resize(0);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float now = Time.time * 1000;
        rate = (now - birthTime)/usingTime;

        float r = EasingFunctions.callName("easeOutQuart",0f,1f,rate);
        
        this.Resize(r);

        if(rate>=1f){
            Destroy(gameObject);
        }
    }

    void Resize(float r){
        for(int x=0;x<visuals.Length;x++){
            string type = "both";
            Vector3 scale = visuals[x].transform.localScale;
            if(x<types.Length) type = types[x];
            if(type=="both"){
                scale.x = r;
                scale.y = r;
            }
            else if(type=="x") scale.x = r;
            else if(type=="y") scale.y = r;
            visuals[x].transform.localScale = scale;
        }

        Vector3 s = this.transform.localScale;
        s.x = Mathf.Abs(s.x) * owner.dir;
        this.transform.localScale = s;
    }

    
}
