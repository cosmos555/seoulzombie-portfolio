using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GetItemPopup : Popup
{
    [SerializeField]
    private GameObject quitButton,skipButton,content;

    [SerializeField]
    private ReSummonItemButton summonButton;
    
    public List<Stuff> list;
    private int idx = 0;
    private bool ended = false;
    private float appearTime = 0f;
    private float appearTerm = 600f;

    [SerializeField]
    private SummonWindow window;
    public SummonWindow Window{
        set{window = value;}
    }

    public bool summon = false;

    private bool skiped = false;

    public SummonButton itemSummonButton;

    // Start is called before the first frame update
    void Start()
    {
        base.Start();
        

        appearTerm = 250;//3000f/list.Count;

    }

    public void Init(){
        
        foreach(Transform child in content.transform)
            Destroy(child.gameObject);

        this.ended = false;
        this.skiped = false;
        this.list = new List<Stuff>();
        this.summon = false;
        this.idx = 0;
        this.appearTerm = 250;
        this.window = null;

        this.skipButton.SetActive(true);
        this.summonButton.gameObject.SetActive(false);
        this.quitButton.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(skiped) return;

        
        float now = Time.time * 1000;

        if(now - appearTime > appearTerm) {
            if(idx<list.Count){
                this.Open();
                
                appearTime = now;
            }
            else{
                if(!this.ended){
                    this.Ended();
                }
            }
        }
        
    }

    void Open(){
        GameObject p = Instantiate(Global.controller.prefabList["Stuff"], new Vector3(0f,0f,0f), Quaternion.identity, content.transform);
                
        StuffButton comp = p.GetComponent<StuffButton>();
        comp.stuff = list[idx];
        comp.JustView = true;
        comp.OpenEffect();
        //OpenEffect
        
        idx++;
    }

    void Ended(){
        this.skipButton.SetActive(false);
        this.quitButton.SetActive(true);
        this.ended = true;
        if(summon) {
            if(this.window != null){
                if(this.window.Tap == "pickup"){
                    if(this.window.PickupCall()){
                        this.summonButton.gameObject.SetActive(false);
                    }
                    else
                        this.summonButton.gameObject.SetActive(true);
                    
                }
                else
                    this.summonButton.gameObject.SetActive(true);
            }
            
        }
    }


    public void Skip(){
        if(this.ended) return;
        this.skiped = true;
        
        while(idx<list.Count){
            this.Open();
        }
        
        this.Ended();
    }
    
}
