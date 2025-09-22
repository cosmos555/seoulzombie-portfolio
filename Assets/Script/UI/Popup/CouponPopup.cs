using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using DG.Tweening;

public class CouponPopup : ScreenPopup
{
    [SerializeField]
    private LocalizeStringEvent message;
    [SerializeField]
    private Text messageText;

    private string errorMessage;
    public string ErrorMessage{
        get{
            return errorMessage;
        }
        set{
            if(value.Equals("none")){
                messageText.text = "";
            }
            else{
                errorMessage = value;
                message.StringReference.SetReference("Error", errorMessage);
                message.RefreshString();
                messageText.transform.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.5f,10,1);
            }
            
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
