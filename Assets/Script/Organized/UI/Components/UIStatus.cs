using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStatus : MonoBehaviour
{
    // Start is called before the first frame update
    public long hp;
    public long maxHp;
    private long _hp;
    
    public int sp;
    public int maxSp;
    private int _sp;

    [SerializeField]
    private Gauge hpGauge, spGauge;


    void Start()
    {
       
    }

    void init(){

    }
    // Update is called once per frame
    void OnGUI()
    {
        if(hp!=_hp){
            long dist = hp-_hp;
            if(dist/10 != 0) dist = dist/10;
            _hp += dist;
        }

        this.hpGauge.SetGauge(maxHp);
        this.hpGauge.SetValue(_hp);

        if(sp!=_sp){
            int dist = sp-_sp;
            if(dist/10 != 0) dist = dist/10;
            _sp += dist;
        }
        
        this.spGauge.SetGauge(maxSp);
        this.spGauge.SetValue(_sp);

        
    }
}
