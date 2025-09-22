using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionWindow : MonoBehaviour
{
    [SerializeField]
    private Transform view;

    [SerializeField]
    private GameObject rowPrefab;

    // Start is called before the first frame update
    void Start()
    {
       DB_Collection.ForEachEntity(
            entity => 
            {

                if(entity.open){
                    GameObject item = Instantiate(this.rowPrefab, new Vector3(0f,0f,0f), Quaternion.identity, this.view);
                    CollectionRow collectionRow = item.GetComponent<CollectionRow>();
                    collectionRow.CollectionNo = entity.no;
                }
                

            }
        );
    }

    // Update is called once per frame
    void OnGUI()
    {
        
    }

    
}
