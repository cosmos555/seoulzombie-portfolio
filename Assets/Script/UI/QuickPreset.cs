using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class QuickPreset : MonoBehaviour
{
    [SerializeField]
    private SimpleEventButton[] buttons;

    [SerializeField]
    private string saveName = "";

    public int Value = 0;

    [SerializeField]
    private QuickSlotButton[] quickslotButtons;

    [SerializeField]
    private bool force = false;

    // Start is called before the first frame update
    void Start()
    {
        for(int i=0;i<buttons.Length;i++){
            int presetNo = i;
            buttons[i].callback = ()=>{
                this.Set(presetNo,force);
            };
        }

        this.Init();
    }

    public void Init(){
        if(saveName!="") this.Value = PlayerPrefs.GetInt(saveName,0);
        this.Set(this.Value,true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Set(int presetNo = 0,bool forced = false,bool save = true){
        
        bool confirm = true;
        
        if(!forced){
            for(int i=this.Value*Calc.QuickslotMax;i<(this.Value+1)*Calc.QuickslotMax;i++){
                if(Global.data.quickslot[i].value!=-1){
                    ActiveDC activeDC = Global.player.active[Global.data.quickslot[i].value];

                    if(activeDC.remainCoolTime>0){
                        Global.controller.SmallNotice("deny_from_cooltime");
                        confirm = false;
                        break;
                    }
                }
            }
        }
        

        if(confirm){
            this.SetQuickSlot(presetNo);
            this.SetButtons(presetNo);
            this.Value = presetNo;
            if(save){
                if(saveName!="") {
                    if(saveName == "PvpMissionPreset"){
                        Global.data.option.pvpQuick = presetNo;
                        Global.data.SaveDicAdd("option");
                    }
                    PlayerPrefs.SetInt(saveName,presetNo);
                }
            }
        }

    }
    
    void SetButtons(int buttonNo){
        for(int i=0;i<buttons.Length;i++){
            if(i==buttonNo){
                buttons[i].ButtonImage.gameObject.SetActive(true);
            }
            else{
                buttons[i].ButtonImage.gameObject.SetActive(false);
            }
        }
    }

    void SetQuickSlot(int presetNo = 0){
        for(int i = 0; i < quickslotButtons.Length; i++){
            quickslotButtons[i].Preset = presetNo;
        }
        Global.controller.RefreshQuickslot();
    }
}
