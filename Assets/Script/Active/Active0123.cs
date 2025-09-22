using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Active0123 : Active
{
    [SerializeField]
    private string projectile;
    // Start is called before the first frame update

    [SerializeField]
    private UnityEngine.Rendering.Universal.Light2D light;

    private bool on = false;
    private float blinkTime;
    [SerializeField]
    private float blink = 300f;

    private float countDownTime;


    [SerializeField]
    private ConditionData condition;
    

    void Start()
    {
        base.Start();
        blinkTime = Time.time * 1000;
        countDownTime = Time.time * 1000;

        Vector3 targetPos = transform.position;
        targetPos.x += 200f*ownerActor.dir;

        transform.DOMove(targetPos,1f).SetEase(Ease.OutCubic).OnComplete(()=>{
           
        });

        GetAggro();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        base.Update();

        float now = Time.time * 1000;

        float count = lifeTime - (now - countDownTime);

        blink = count/10f;

        float diff = now - blinkTime;

        if(diff<=0f) diff=1f;
        if(on) light.intensity = diff/blink;
        else light.intensity = 1f - diff/blink;

        if(diff>=blink)
        {
            blinkTime = now;
            on = !on;
            if(on) Global.soundManager.Play("Signal");
        }

        
    }

    void GetAggro(){
        var arr = GameObject.FindGameObjectsWithTag("Monster");
        foreach(GameObject monster in arr){
            Actor actor = monster.GetComponent<Actor>();
            if(actor.hp>0){
                if(actor.Type=="monster")
                    Calc.AddCondition(monster,this.condition,this.gameObject);
            }
                
        }
    }

    public override void ActiveEnd(){
        GameObject expl = Global.poolManager.GetObject(projectile);
        Projectile _expl = expl.GetComponent<Projectile>();
        _expl.transform.position = transform.position;
        _expl.deal = this.MakeDeal();
        _expl.Owner = this.ownerActor;//오너도 전달
        _expl.Init();
    }

    void OnTriggerExit2D(Collider2D other)
    {
       
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
       
    }
}
