using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionPopup : ScreenPopup
{
    [SerializeField]
    private Slider masterSlider,BGMSlider,SFXSlider,HealSlider;

    [SerializeField]
    private TextMeshProUGUI masterText,BGMText,SFXText,HealText;

    [SerializeField]
    private Toggle dmgTxtToggle,goldTxtToggle,expTxtToggle,recToggle;

    private bool loaded = false;
    // Start is called before the first frame update
    void Start()
    {
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume",0f);
        BGMSlider.value = PlayerPrefs.GetFloat("BGMVolume",0f);
        SFXSlider.value = PlayerPrefs.GetFloat("SFXVolume",0f);
        HealSlider.value = Global.data.HealCondition;

        
        

        if(Global.data.dmgTxtOn==1) dmgTxtToggle.isOn = true;
        else dmgTxtToggle.isOn = false;
        if(Global.data.goldTxtOn==1) goldTxtToggle.isOn = true;
        else goldTxtToggle.isOn = false;
        if(Global.data.expTxtOn==1) expTxtToggle.isOn = true;
        else expTxtToggle.isOn = false;

        if(Global.data.recHighOn==1) recToggle.isOn = true;
        else recToggle.isOn = false;
        

        this.SetText();
        loaded = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetText(){
        //-40~0
        masterText.text = (int)(((40+masterSlider.value)/40)*100)+"%";
        BGMText.text = (int)(((40+BGMSlider.value)/40)*100)+"%";
        SFXText.text = (int)(((40+SFXSlider.value)/40)*100)+"%";
        //0~1
        HealText.text = (int)(HealSlider.value*100)+"%";
    }


    public void OnValueChanged(bool on){
        if(loaded){
            if(dmgTxtToggle.isOn) PlayerPrefs.SetInt("dmgTxtOn", 1);
            else PlayerPrefs.SetInt("dmgTxtOn", 0);
            Global.data.dmgTxtOn = PlayerPrefs.GetInt("dmgTxtOn",1);
            if(goldTxtToggle.isOn) PlayerPrefs.SetInt("goldTxtOn", 1);
            else PlayerPrefs.SetInt("goldTxtOn", 0);
            Global.data.goldTxtOn = PlayerPrefs.GetInt("goldTxtOn",1);
            if(expTxtToggle.isOn) PlayerPrefs.SetInt("expTxtOn", 1);
            else PlayerPrefs.SetInt("expTxtOn", 0);
            Global.data.expTxtOn = PlayerPrefs.GetInt("expTxtOn",1);
            
            if(recToggle.isOn) PlayerPrefs.SetInt("recHighOn", 1);
            else PlayerPrefs.SetInt("recHighOn", 0);
            Global.data.recHighOn = PlayerPrefs.GetInt("recHighOn",1);
        }
    }

    public void SliderChanged(){
        if(loaded){
            Global.soundManager.SetVolume("Master", masterSlider.value);
            PlayerPrefs.SetFloat("MasterVolume", masterSlider.value);

            Global.soundManager.SetVolume("BGM", BGMSlider.value);
            PlayerPrefs.SetFloat("BGMVolume", BGMSlider.value);

            Global.soundManager.SetVolume("SFX", SFXSlider.value);
            PlayerPrefs.SetFloat("SFXVolume", SFXSlider.value);

            Global.data.HealCondition = HealSlider.value;
            PlayerPrefs.SetFloat("HealCondition", HealSlider.value);

            PlayerPrefs.Save();
        }
        
        this.SetText();
        
    }
}
