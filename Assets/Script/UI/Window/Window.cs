using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Window : MonoBehaviour
{
    
    [SerializeField]
    protected string tap = "";
    public string Tap{
        get{return this.tap;}
        set{
            this.tap = value;
            this.TapRefresh();
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }


    protected virtual void TapRefresh(){
        
    }


}
