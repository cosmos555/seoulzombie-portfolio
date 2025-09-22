using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class WealthEffect : MonoBehaviour
{
    [SerializeField]
    private string type;
    public int value=0;

    [SerializeField]
    private Wealth wealth;
    public Wealth Wealth{
        set{
            wealth = value;
        }
    }

    [SerializeField]
    private GameObject gold,dia;

    private float startTime;
    private float endTime=0f;

    private Vector3 target;
    public delegate void func();
    private func callback;
    public func Callback{
        set{
            callback = value;
        }
    }
    // Start is called before the first frame update
    void Start()
    {

        
        float delay = 0f;
        var sType = new Wealth().GetType();
        var fields = sType.GetFields();
        foreach(var member in fields) {
            int value = System.Convert.ToInt32(member.GetValue(wealth));
            if(value == 0) continue;
            if(member.Name == "dia"){
                for(int i=0;i<5;i++)
                {
                    GameObject e = Instantiate(dia, transform.position, Quaternion.identity,Global.controller.transform);
                    e.transform.DOMove(new Vector3(e.transform.position.x+Random.Range(-180f,180f),e.transform.position.y+Random.Range(-180f,180f),e.transform.position.z),0.4f+delay).SetEase(Ease.OutBack).OnComplete(()=>{
                        e.transform.DOMove(Global.controller.DiaBox.Icon.transform.position,0.4f).SetEase(Ease.InQuart).OnComplete(()=>{
                            Global.soundManager.Play("Dia");
                            Destroy(e);
                        });
                    });
                    delay += 0.05f;
                }
                endTime = 0.8f;
            }
            else if(member.Name == "gold"){
                for(int i=0;i<5;i++)
                {
                    GameObject e = Instantiate(gold, transform.position, Quaternion.identity,Global.controller.transform);
                    e.transform.DOMove(new Vector3(e.transform.position.x+Random.Range(-180f,180f),e.transform.position.y+Random.Range(-180f,180f),e.transform.position.z),0.4f+delay).SetEase(Ease.OutBack).OnComplete(()=>{
                        e.transform.DOMove(Global.controller.GoldBox.Icon.transform.position,0.4f).SetEase(Ease.InQuart).OnComplete(()=>{
                            Global.soundManager.Play("Gold");
                            Destroy(e);
                        });
                    });
                    delay += 0.05f;
                }
                endTime = 0.8f;
            }
            else{
                SmallNotice sn = Global.controller.SmallNotice("get_"+member.Name,new[] {new{count=value.ToString("#,#0")}});
                
            }
        }

        
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.time;
        if(now - startTime > endTime) {
            for(int i=0;i<wealth.Count;i++){
                if(wealth[i]>0){
                    Global.data.PlayerGetWealth(i+1,(long)wealth[i]);
                }
            }
            Global.data.SaveDicAdd("wealth",true);
            Destroy(gameObject);
        }
    }
}
