using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConditionBar : MonoBehaviour
{
    private List<int> noList = new List<int>();
    private List<GameObject> objList = new List<GameObject>();
    [SerializeField]
    private GameObject icon;
    private int cnt=0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float start = -0.1f * (cnt-1);
        int x=0;

        foreach(Transform transform in transform) {
            transform.localPosition = new Vector3(start+(x*0.2f),0f,0f);
            x++;
        }
    }

    public void AddIcon(int no,Sprite sprite){

        foreach(int n in noList){//겹치는게 있는지 검사
            if(n==no) return;
        }

        var s = Instantiate(icon, Vector3.zero, Quaternion.identity);
        s.GetComponent<Icon>().sprite = sprite;
        s.transform.parent = transform;
        s.transform.localScale = new Vector3(1f, 1f, 1f);

        objList.Add(s);
        noList.Add(no);
        cnt++;
    }

    public void DelIcon(int no){
        for(int x=0;x<noList.Count;x++){
            if(noList[x] == no){
                Destroy(objList[x]);
                objList.Remove(objList[x]);
                noList.Remove(noList[x]);
                cnt--;
                return;
            }
        }
    }
}
