using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoragePopup : ScreenPopup
{

    [SerializeField]
    private StuffButton dropBox1,dropBox2,dropBox3,dropBox4;

    [SerializeField]
    private GameObject empty;

    bool active = true;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void OnGUI()
    {
            Refresh();

    }

    void Refresh(){
        int count = 0;
        if(Global.data.wealth.dropBox1>0){
            if(!dropBox1.gameObject.activeSelf)
                dropBox1.gameObject.SetActive(true);
            dropBox1.SetCount(Global.data.wealth.dropBox1);
            count++;
        }
        else{
            if(dropBox1.gameObject.activeSelf)
                dropBox1.gameObject.SetActive(false);
        }

        if(Global.data.wealth.dropBox2>0){
            if(!dropBox2.gameObject.activeSelf)
                dropBox2.gameObject.SetActive(true);
            dropBox2.SetCount(Global.data.wealth.dropBox2);
            count++;
        }
        else{
            if(dropBox2.gameObject.activeSelf)
                dropBox2.gameObject.SetActive(false);
        }

        if(Global.data.wealth.dropBox3>0){
            if(!dropBox3.gameObject.activeSelf)
                dropBox3.gameObject.SetActive(true);
            dropBox3.SetCount(Global.data.wealth.dropBox3);
            count++;
        }
        else{
            if(dropBox3.gameObject.activeSelf)
                dropBox3.gameObject.SetActive(false);
        }

        if(Global.data.wealth.dropBox4>0){
            if(!dropBox4.gameObject.activeSelf)
                dropBox4.gameObject.SetActive(true);
            dropBox4.SetCount(Global.data.wealth.dropBox4);
            count++;
        }
        else{
            if(dropBox4.gameObject.activeSelf)
                dropBox4.gameObject.SetActive(false);
        }


        if(count>0){
            if(empty.activeSelf)
                empty.SetActive(false);
        }
        else{
            if(!empty.activeSelf)
                empty.SetActive(true);
        }
    }
}
