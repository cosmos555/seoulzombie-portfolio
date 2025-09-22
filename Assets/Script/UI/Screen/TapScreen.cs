using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class TapScreen : MonoBehaviour
{
    void Start()
    {

    }
  
    void OnEnable(){
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform);
    }

}