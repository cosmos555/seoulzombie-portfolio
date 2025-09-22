using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class TutorialCloseButton : ButtonAnimation
{
   
    [SerializeField]
    private GameObject tutorial,icon;

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();
        
    }

    public override void Execute()
    {
        
        // else

        transform.parent.DOPunchScale(new Vector3(0.1f,0.1f,0.1f),0.1f);
       if(tutorial.activeSelf){
            icon.transform.DORotate(new Vector3(0f,0f,270f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
            });
            tutorial.SetActive(false);
       }
       else{
            icon.transform.DORotate(new Vector3(0f,0f,90f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{
            });
            tutorial.SetActive(true);
       }
    }
}
