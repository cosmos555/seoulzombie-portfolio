using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPoolManager : PoolManager
{
    [SerializeField]
    private GameObject poolPrefab;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }

    public void SetMonsterPool(MonsterRate[] monsterRates){
        foreach(MonsterRate monsterRate in monsterRates){
            if(list.ContainsKey(monsterRate.monster.name)) continue;
            ObjectPool pool = Instantiate(poolPrefab,transform).GetComponent<ObjectPool>();
            pool.PoolingObjectPrefab = monsterRate.monster;
            pool.gameObject.name = monsterRate.monster.name;
            list.Add(pool.gameObject.name,pool);
        }
    }

}
