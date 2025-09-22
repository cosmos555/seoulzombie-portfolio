using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour{


    [SerializeField]
    private GameObject poolingObjectPrefab;
    public GameObject PoolingObjectPrefab { 
        get { return poolingObjectPrefab; } 
        set { poolingObjectPrefab = value; }
    }

    [SerializeField]
    private int initCount = 10;

    [SerializeField]
    private Queue<GameObject> poolingObjectQueue = new Queue<GameObject>();

    private void Start()
    {
        Initialize();
        //poolingObjectQueue 
        
    }

    private void Initialize()
    {
        for(int i = 0; i < initCount; i++)
        {
            poolingObjectQueue.Enqueue(CreateNewObject());
        }
    }

    
    private GameObject CreateNewObject()
    {
        var newObj = Instantiate(poolingObjectPrefab,transform);
        return newObj;
    }


    public GameObject GetObject(Vector3 pos)
    {

        if(this.poolingObjectQueue.Count<2) poolingObjectQueue.Enqueue(CreateNewObject());

        var obj = this.poolingObjectQueue.Dequeue();
        obj.transform.SetParent(null);
        obj.transform.position = pos;
        obj.SetActive(true);

        return obj;

    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(this.transform);
        this.poolingObjectQueue.Enqueue(obj);
    }

}