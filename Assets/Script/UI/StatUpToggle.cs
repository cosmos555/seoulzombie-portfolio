using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatUpToggle : RadioGroupScript
{
    private int level=-1;
    [SerializeField]
    private RadioScript[] buttons;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnGUI()
    {
        if(level != Global.data.level){
            level = Global.data.level;
            for(int x=0;x<buttons.Length;x++){
                if(buttons[x].Level<=level){
                    buttons[x].gameObject.SetActive(true);
                }else{
                    buttons[x].gameObject.SetActive(false);
                }
            }
        }
    }
    public override void SetValue(int val){
        this.val = val;
    }
}