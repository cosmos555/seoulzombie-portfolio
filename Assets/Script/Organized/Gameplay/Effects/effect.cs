using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class effect : MonoBehaviour
{
    [SerializeField]
    private float lifeTime;

    private string poolName = "";
    // Start is called before the first frame update
    void Start()
    {
        if(transform.parent != null)
            if(transform.parent.gameObject.CompareTag("Pool"))
                this.poolName = transform.parent.gameObject.name;

        if(this.poolName != ""){
            gameObject.SetActive(false);
        }
    }

    public void Init(){

        Vector3 pos = transform.position;
        pos.z = -pos.y;
        transform.position = pos;
        StartCoroutine(Ending());
    }

    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator Ending(){
        yield return new WaitForSeconds(this.lifeTime/1000f);
        EndObject();
    }

    public void OnParticleSystemStopped()
    {
        EndObject();
    }

    public void EndObject(){
        if(poolName!="")
            Global.poolManager.ReturnObject(poolName,gameObject);
        else
            Destroy(gameObject);
    }
}
