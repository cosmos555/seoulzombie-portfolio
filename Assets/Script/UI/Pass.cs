using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pass : MonoBehaviour
{
    private DB_Pass dbpass;
    public DB_Pass DBPass{
        get{
            return dbpass;
        }
        set{
            dbpass = value;
        }
    }

    [SerializeField]
    private Window window;
    public Window Window{
        get{
            return window;
        }
        set{
            window = value;
        }
    }

    private List<PassRow> passRowList = new List<PassRow>();
    

    [SerializeField]
    private PassRow firstRow;
  
    // Start is called before the first frame update
    void Start()
    {
        firstRow.Min = dbpass.min;
        firstRow.Max = firstRow.Min+dbpass.term/2;
        firstRow.PassName = dbpass.name;
        for(int i=0;i<dbpass.count;i++){
            GameObject passRowObject = Instantiate(Global.controller.prefabList["PassRow"]);
            passRowObject.transform.SetParent(this.transform);
            passRowObject.transform.localScale = new Vector3(1, 1, 1);
            PassRow passRow = passRowObject.GetComponent<PassRow>();
            passRow.Value = dbpass.min + (i+1)*dbpass.term;
            passRow.Min = dbpass.min + (i+1)*dbpass.term - (dbpass.term/2f);
            passRow.Max = dbpass.min + (i+1)*dbpass.term + (dbpass.term/2f);
            passRow.No = i;
            passRow.PassName = dbpass.name;
            passRow.Wealth = dbpass.wealth;
            if(passRow.FreeStuff != null){
                passRow.FreeStuff.stuff.type = "wealth";
                passRow.FreeStuff.stuff.value = dbpass.freeRewardType;
                passRow.FreeStuff.stuff.count = dbpass.freeRewardCount;
            }
            if(passRow.PaidStuff != null){
                passRow.PaidStuff.stuff.type = "wealth";
                passRow.PaidStuff.stuff.value = dbpass.paidRewardType;
                passRow.PaidStuff.stuff.count = dbpass.paidRewardCount;
            }
            
            if(i==dbpass.count-1){
                passRow.Last = true;
            }
            passRowList.Add(passRow);
        }

        if(window.Tap != dbpass.name){
            this.gameObject.SetActive(false);
        }
    }

    public void ReceiveAll(){
        foreach(PassRow passRow in passRowList){
            passRow.ReceiveAll();
        }
    }

    public void Refresh(){
        foreach(PassRow passRow in passRowList){
            passRow.Refresh();
        }
    }


    // Update is called once per frame
    void OnGUI()
    {   
        
    }

}
