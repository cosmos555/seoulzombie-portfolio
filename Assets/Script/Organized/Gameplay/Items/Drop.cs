using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Drop : MonoBehaviour
{
    
    public GameObject image;
    
    
    public string soundName;

    protected string poolName = "";

    public bool eaten = false;
    protected Color color;
    
    [SerializeField]
    protected bool start = false;

    [SerializeField]
    protected SpriteRenderer shadow;

    public float delay = 0f;
    protected float birthTime = 0f;

    // Start is called before the first frame update
    protected void Start()
    {
        birthTime = Time.time;
        eaten = false;
        start = false;
    }

    // Update is called once per frame
    protected void FixedUpdate()
    {
        if(Global.controller.SleepMode) Obtain();
    }

    public virtual void Obtain(){
        if(poolName != "") Global.poolManager.ReturnObject(poolName,gameObject);
        else Destroy(gameObject);
    }

    public virtual void Acquired(Collider2D other) {}
    
}
