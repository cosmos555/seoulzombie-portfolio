using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummonExpGauge : MonoBehaviour
{
    [SerializeField]
    private GameObject lv,exp,bar;
    
    private int _exp=-1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        
        int nexp = 0;
        
        if(Global.data != null)
            nexp = Global.data.wealth.weapon_summon_exp;

        if(nexp != _exp){
            
            _exp = nexp;

            int level = Calc.GetSummonLevel(_exp);
            lv.GetComponent<Text>().text = "LEVEL "+level;


            int lexp = Calc.GetSummonExp(level);
            int x = _exp- lexp;
            int y = Calc.GetSummonExp(level+1)-lexp;
            if(level>=5) {
                x = 2000;
                y = 2000;
            }
            exp.GetComponent<Text>().text = x.ToString("#,#0")+"/"+y.ToString("#,#0");

            float rate = (float)x/(float)y;
            if(rate>1f) rate=1f;

            bar.GetComponent<RectTransform>().sizeDelta = new Vector2(295f * (rate),35);
        }
    }
}
