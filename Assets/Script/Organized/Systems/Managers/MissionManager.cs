using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    private string type;
    private int level;

    [SerializeField]
    private GameObject[] obj;


    // Start is called before the first frame update
    void Start()
    {
        GameObject missionData = GameObject.Find("MissionData");
        MissionData data = missionData.GetComponent<MissionData>();

        type = data.type;
        level = data.level;

        
        GameObject background = DB_Background.Entity(Random.Range(0,DB_Background.CountEntities)).prefab;


        Instantiate(background, new Vector3(0f,0f,0f), Quaternion.identity);

        Destroy(missionData);


        for(int i=0;i<20;i++){
            int idx = Random.Range(0,obj.Length);
            int x = Random.Range(Calc.mapMinX,Calc.mapMaxX);
            int y = Random.Range(Calc.mapMinY,Calc.mapMaxY);
            Instantiate(obj[idx], new Vector3(x,y,y), Quaternion.identity);
        }


        for(int i=0;i<100;i++){
            int x = Random.Range(Calc.mapMinX,Calc.mapMaxX);
            int y = Random.Range(Calc.mapMinY,Calc.mapMaxY);
            GameObject mon = Instantiate(DB_Monster.Entity(Random.Range(0,DB_Monster.CountEntities)).prefab, new Vector3(x,y,y), Quaternion.identity);
            mon.GetComponent<Monster>().Level = level*5;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
