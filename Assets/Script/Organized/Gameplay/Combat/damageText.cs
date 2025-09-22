using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class DamageText : MonoBehaviour
{
    TextMeshPro textMP;

    public long damage = 0;
    private float scale = 2.0f;

    private float birthTime;
    private Vector3 startPos;
    private Vector3 endPos;

    [SerializeField]
    private TextMeshPro text;
    [SerializeField]
    private string added = "";

    [SerializeField]
    private Ease moveEase = Ease.Linear,scaleEase = Ease.Linear;

    private string poolName = "";

    private int number = 0;
    public int Number{
        set{number = value;}
        get{return number;}
    }

    private bool player = false;
    public bool Player{
        set{player = value;}
    }

    private bool critical = false;
    public bool Critical{
        set{critical = value;}
    }

    private bool moveend = false, scaleend = false;
  
    // Start is called before the first frame update
    void Start()
    {
        
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        
        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
        else{
            Init();
        }
    }

    public void Init(){
        
      
        this.scale = 3.0f;
        if(player){
            if(critical) {
                text.color = new Color(1.0f,0f,0f,0.8f);
                this.scale = 4.0f;
            }
            else if(damage<0) {
                text.color = new Color(0f,0.8f,0f,0.8f);
                damage *= -1;
            }
            else{
                text.color = new Color(1f,0.55f,0.2f,0.8f);
            }
        }
        else{
            if(critical) {
                text.color = new Color(1.0f,0.8f,0f,0.8f);
                this.scale = 4.0f;
            }
            else if(damage<0) {
                text.color = new Color(0f,0.8f,0f,0.8f);
                damage *= -1;
            }
            else{
                text.color = new Color(1f,1f,1f,0.8f);
            }
        }
        
        
        text.text = added+Calc.NumberStr(damage);

        this.birthTime = Time.time * 1000;


        this.startPos = transform.position;
        this.endPos = this.startPos;
        this.endPos.y+= 50f+(number*20f);//Random.Range(55.0f+(number*20f),65.0f+(number*20f));
        this.endPos.z = -300;
        var pos = transform.position;
        pos.z=-300;
        transform.position = pos;
        
        transform.localScale = new Vector3(0,0,0);


        transform.DOMove(this.endPos,0.8f).SetEase(moveEase).OnComplete(()=>{
            moveend = true;
        });

        transform.DOScale(this.scale,0.8f).SetEase(scaleEase).OnComplete(()=>{
            scaleend = true;
        });
    }

    // Update is called once per frame
    void Update()
    {
        var now = Time.time * 1000;


        // //textMP.color = new Color(1f,0,0,Mathf.Lerp(textMP.color.a,0,Time.deltaTime*10));

        if(moveend&&scaleend){
            if(now - this.birthTime > 1000){
                if(poolName != ""){
                    Global.poolManager.ReturnObject(poolName,gameObject);
                }
                else
                    Destroy(gameObject);
            }
        }
        
    }
}
