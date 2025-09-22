using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attract : MonoBehaviour
{
    [SerializeField]
    private GameObject owner;
    
    private List<Actor> triggerList = new List<Actor>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        for(int i = 0; i < triggerList.Count; i++){
            Actor actor = triggerList[i];
            if(actor.target==null){
                actor.target = owner;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.isTrigger)
        {
            string targetTag = "Monster";
            if(this.owner!=null){
                if(this.owner.tag == "Monster") targetTag = "Player";
            }
            
            if (other.gameObject.tag == targetTag){
                Actor actor = other.GetComponent<Actor>();
                if(!this.triggerList.Contains(actor))
                {
                    //add the object to the list
                    this.triggerList.Add(actor);
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.isTrigger)
        {
            string targetTag = "Monster";
            if(this.owner!=null){
                if(this.owner.tag == "Monster") targetTag = "Player";
            }
            
            if (other.gameObject.tag == targetTag){
                Actor actor = other.GetComponent<Actor>();
                if(this.triggerList.Contains(actor))
                    this.triggerList.Remove(actor);
            }
        }
    }
    
}
