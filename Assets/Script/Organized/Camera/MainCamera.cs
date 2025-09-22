using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public GameObject target;
    private GameObject _target;

    [SerializeField]
    private float focusTime = 0f;

    [SerializeField]
    private float zoom = 199f;
    [SerializeField]
    private float snipeAlpha = 0f;
    private Color snipeColor;

    [SerializeField]
    private Camera cam;
    
    [SerializeField]
    private GameObject snipe;

    public bool stop = false;

    public float x=0f;

    private float shake = 0f;
    public float Shake{
        set{shake = value;}
    }
    private bool shaken = false;

    private float worldWidth = 0f;
    public float WorldWidth{
        get{return this.worldWidth;}
    }
    private float worldHeight = 0f;
    public float WorldHeight{
        get{return this.worldHeight;}
    }

    private Vector3 localPosition;
    // Start is called before the first frame update
    void Start()
    {
        this._target = this.target;
        this.snipeColor = this.snipe.GetComponent<SpriteRenderer>().color;

        Global.mainCamera = this;
        
        float aspect = (float)Screen.width / (float)Screen.height;
        this.worldHeight = cam.orthographicSize * 2f;
        this.worldWidth = this.worldHeight * aspect;
    }

    // Update is called once per frame
    void Update()
    {   
        if(stop) return;
        var now = Time.time * 1000;
        if(this.target != null){
            var t = transform.position;
            t.x += (target.transform.position.x - t.x)/10;
            //t.
            t = ClampCamera(t);

            
            t.x += x;
            transform.position = t + localPosition;
        }

        if(this.focusTime != 0f && now>this.focusTime + 1000){
            Time.timeScale = 1.0f;
            this.target = this._target;
            this.zoom = 199f;
            this.snipeAlpha = 0f;
            this.focusTime = 0f;
        }

        if(this.zoom != cam.orthographicSize){
            float diff = this.zoom - cam.orthographicSize;
            if(Mathf.Abs(diff)<1){
                cam.orthographicSize = this.zoom;
            }
            else{
                cam.orthographicSize += diff/10;
            }
        }
        if(this.snipeAlpha != snipeColor.a){
            float diff = this.snipeAlpha - snipeColor.a;
            if(Mathf.Abs(diff)<0.01f){
                snipeColor.a = this.snipeAlpha;
            }
            else{
                snipeColor.a += diff/10;
            }
            this.snipe.GetComponent<SpriteRenderer>().color = snipeColor;
        }


        if(this.shake>0f){
            this.shake -= Time.deltaTime;
            localPosition = new Vector3(Random.Range(-2.5f,2.5f),Random.Range(-2.5f,2.5f),0f);

            
            this.shaken = true;
        }
        else if(this.shake<=0f){
            if(this.shaken){
                localPosition = Vector3.zero;
                
                this.shaken = false;
            }
        }
        
    }
    public void Focus(GameObject t){
        this.Focus(t,false);
    }
    public void Focus(GameObject t,bool emphasis){
        Time.timeScale = 0.3f;
        this.zoom = 150f;
        if(emphasis) this.snipeAlpha = 0.8f;
        this.target = t;
        this.focusTime = Time.time * 1000;
    }

    public void SetTarget(GameObject t){
        this.target = t;
        this._target = this.target;
    }

    Vector3 ClampCamera(Vector3 pos){
        if(Global.controller.MapManager == null) return pos;

        float camHeight = cam.orthographicSize;
        float camWidth = cam.orthographicSize * cam.aspect;

        float minX = Global.controller.MapManager.MapMinX + camWidth;
        float maxX = Global.controller.MapManager.MapMaxX - camWidth;

        float minY = -199f + camHeight;
        float maxY = 199f - camHeight;

        float newX = pos.x;
        float newY = Mathf.Clamp(this.target.transform.position.y+50,minY,maxY);
        if(Global.controller.MapManager.MapMinX!=0f)
        {
            if(pos.x<minX) newX = minX;
        }
        if(Global.controller.MapManager.MapMaxX!=0f)
        {
            if(pos.x>maxX) newX = maxX;
        }
        
        
        pos.x = newX;
        pos.y = newY;
        return pos;
    }
}
