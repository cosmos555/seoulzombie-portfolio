using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PassiveCover : MonoBehaviour
{
    private int level;
    public int Level{
        set{level = value;}
        get{return level;}
    }

    [SerializeField]
    private Text levelText;
    // Start is called before the first frame update
    void Start()
    {
        levelText.text = "Lv."+level.ToString();
    }

    // Update is called once per frame
    void OnGUI()
    {
        if(Global.data.level>=this.level){
            this.gameObject.SetActive(false);
        }
    }
}
