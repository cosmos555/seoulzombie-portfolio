using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : Window
{
    [System.Serializable]
    public class TapObject : CustomDic.SerializableDictionary<string, GameObject>
    {

    }
    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    private TapObject tapObject;

    // Start is called before the first frame update
    void Start()
    {
        this.TapRefresh();
    }


    // Update is called once per frame
    void OnGUI()
    {
    }

    protected override void TapRefresh(){
        foreach(var tap in tapObject){
            if(tap.Key == this.Tap){
                tap.Value.SetActive(true);
            }
            else
                tap.Value.SetActive(false);
        }
    }
}
