using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{

    [System.Serializable]
    protected class PoolDic : CustomDic.SerializableDictionary<string, ObjectPool>
    {

    }

    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    protected PoolDic list;


    // Start is called before the first frame update
    protected void Start()
    {
        Global.poolManager = GetComponent<PoolManager>();
    }

    // Update is called once per frame
    protected void Update()
    {
        
    }
    public GameObject GetObject(string name){
        return GetObject(name,Vector3.zero);
    }
    public GameObject GetObject(string name,Vector3 pos){
        if(list.ContainsKey(name)){
            return list[name].GetObject(pos);
        }
        Calc.Log("PoolManager.GetObject() : "+name+" is not exist");
        return null;
    }

    public void ReturnObject(string name,GameObject obj){
        if(list.ContainsKey(name)){
            list[name].ReturnObject(obj);
        }
    }
}
