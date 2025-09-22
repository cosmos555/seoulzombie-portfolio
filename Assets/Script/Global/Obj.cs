using UnityEngine;


public class Obj : MonoBehaviour
{
    public GameObject dmgText;
    public GameObject sceneData;
    public GameObject dropItem;
    public GameObject expText;

    void Start()
    {
        
        Global.obj = GetComponent<Obj>();
    }
}