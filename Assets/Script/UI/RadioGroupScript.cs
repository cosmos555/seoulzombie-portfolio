using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadioGroupScript : MonoBehaviour
{
    [SerializeField]
    protected int val;
    public int Val{
        get{return val;}
        set{val = value;}
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void SetValue(int val){
        this.val = val;
    }
}
