using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainBackground : MonoBehaviour
{
    [SerializeField]
    private Image[] imageList;

    [SerializeField]
    private RectTransform UIRect; 

    [SerializeField]
    private float width,height;


    private float screenWidth = 0f;
    private float screenHeight = 0f;
    // Start is called before the first frame update
    void Start()
    {
        Resize();
    }

    // Update is called once per frame
    void OnGUI()
    {
        if(this.screenWidth!=this.UIRect.rect.width || this.screenHeight!=this.UIRect.rect.height){
            Resize();
        }
    }

    void Resize(){
        this.screenWidth = this.UIRect.rect.width;
        this.screenHeight = this.UIRect.rect.height;

        float widthRate = this.screenWidth/this.width;
        float heightRate = this.screenHeight/this.height;

        float rate = 0f;

        if(widthRate>heightRate){
            rate = widthRate;
        }
        else{
            rate = heightRate;
        }

        foreach(var i in this.imageList){
            RectTransform iRect = i.rectTransform;
            iRect.sizeDelta = new Vector2(iRect.rect.width*rate,iRect.rect.height*rate);
        }


    }
}
