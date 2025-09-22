using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class ImageLocalize : MonoBehaviour
{
    [System.Serializable]
    private class ImageDic : CustomDic.SerializableDictionary<string, Sprite>
    {

    }

    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    private ImageDic list;

    [SerializeField]
    private Sprite defaultSprite;

    [SerializeField]
    private Image image;

    [SerializeField]
    private string local;

    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        if(this.local != LocalizationSettings.SelectedLocale.Identifier.Code){
            this.local = LocalizationSettings.SelectedLocale.Identifier.Code;
            
            if(this.list.ContainsKey(this.local)){
                this.image.sprite = this.list[this.local];
            }
            else{
                this.image.sprite = this.defaultSprite;
            }
        }
    }

}
