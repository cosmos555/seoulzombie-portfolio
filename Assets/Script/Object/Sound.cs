using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : MonoBehaviour
{
    [SerializeField]
    private AudioSource[] list;

    [SerializeField]
    private bool random = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play(){
        int seed = 0;
        if(random) seed = Random.Range(0,list.Length);
        for(int i=0;i<list.Length;i++){
            int x = (i + seed)%list.Length;
            if(!list[x].isPlaying){
                list[x].Play();
                break;
            }
        }
    }
}
