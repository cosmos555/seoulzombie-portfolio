using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RankWindow : MonoBehaviour
{

    bool active = true;

    [SerializeField]
    private RankRow[] rows;

    [SerializeField]
    private RankRow myRank;

    // Start is called before the first frame update
    void Start()
    {
       
    }


    // Update is called once per frame
    void OnGUI()
    {
        //     //Calc.Log("rankwindow active");

    }

    void OnEnable(){
        this.Refresh();
    }

    void Refresh(){
        Global.data.GetProgressLeaderboard((leaderboard)=>{
            int x=0;
            foreach (var entry in leaderboard)
            {

                if(!rows[x].gameObject.activeSelf) rows[x].gameObject.SetActive(true);
                rows[x].Entry = entry;

                x++;
            }
            for(int i=x;i<rows.Length;i++){
                if(rows[x].gameObject.activeSelf) rows[i].gameObject.SetActive(false);
            }
        },100);

        if(Global.data.wealth.progress>0){
            myRank.gameObject.SetActive(true);
            Global.data.GetProgressAroundLeaderboad((leaderboard)=>{
                foreach (var entry in leaderboard)
                {
                    myRank.Entry = entry;
                }
            },1);
        }
        else{
            myRank.gameObject.SetActive(false);
        }
        

    }

    
}
