using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Background : MonoBehaviour,IPointerClickHandler
{
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
   
    }

    public void OnPointerClick(PointerEventData pointerEventData){//타게팅 취소
        
        Player player = GameObject.Find("Player").GetComponent<Player>();
        player.target = null;
        player.FixedTarget = false;
    } 
}
