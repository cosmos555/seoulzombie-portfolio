using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class NPC : MonoBehaviour,IPointerClickHandler
{
    [SerializeField]
    private string type;

    private float scale;
    // Start is called before the first frame update
    void Start()
    {
        scale = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData pointerEventData){
        transform.DOScale(new Vector3(scale*1.1f,scale*1.1f,1f),0f).OnComplete(()=>{
            transform.DOScale(new Vector3(scale,scale,1f),0.3f).SetEase(Ease.OutBounce).OnComplete(()=>{

            });
        });

        Global.controller.WindowOnOff(type);
    } 

    
    //     //GameObject player = GameObject.Find("Player");
    //     //player.GetComponent<Player>().target = this.gameObject;
}
