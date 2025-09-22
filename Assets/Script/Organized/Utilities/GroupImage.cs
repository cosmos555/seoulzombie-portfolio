using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class GroupImage : MonoBehaviour
{
    public int groupNo=0;
    public string name;
    
    [SerializeField]
    private Image image;
    [SerializeField]
    private LocalizeStringEvent text;
    // Start is called before the first frame update
    void Start()
    {
        if(this.groupNo != 0){
            var group = DB_MapGroup.Entity(this.groupNo);
            this.image.sprite = group.image;//Resources.Load<Sprite>("image/background/"+this.groupNo+"_2");
        }

        text.StringReference.SetReference("MapGroupName", this.name);
        text.RefreshString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
