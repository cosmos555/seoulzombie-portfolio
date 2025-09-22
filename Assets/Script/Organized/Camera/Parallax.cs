using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField]
    private float length, startpos;
    private GameObject cam;
    public float parallaxEffect;
    public int image_count = 9;
    [SerializeField]
    private float autoSpeed = 0f;

    [SerializeField]
    private float autoX = 0f;

    // Start is called before the first frame update
    void Start()
    {
        startpos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x * image_count;

        this.cam = GameObject.Find("MainCamera");

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(this.cam != null){
            if(autoSpeed != 0) autoX += autoSpeed;


            float distParallax = (cam.transform.position.x + autoX) * parallaxEffect;
            float distScroll = cam.transform.position.x - distParallax;
            
            float pos = (startpos + distParallax);
            

            transform.position = new Vector3(pos, transform.position.y, transform.position.z);

            if(-length/2 > startpos - distScroll) {     //시작점에서 너무 커질 경우
                startpos += length;
            }
            else if(length/2 < startpos - distScroll) {    //시작점에서 너무 작아질 경우
                startpos -= length;
            }

            
        }
        
    }
}
