using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformDefine : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        #if UNITY_EDITOR
        #endif

        #if UNITY_IOS
        #endif

        #if UNITY_ANDROID
        #endif
    }

}
