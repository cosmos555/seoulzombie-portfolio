using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{

    [System.Serializable]
    private class SoundDic : CustomDic.SerializableDictionary<string, Sound>
    {

    }

    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    private SoundDic list;

    [System.Serializable]
    private class BGMDic : CustomDic.SerializableDictionary<string, AudioSource>
    {

    }

    // //Entitys 코드 분류에 따라, 엔티티 프리팹을 딕셔너리에 저장 
    [SerializeField]
    private BGMDic bgmList;

    private string currentBGM = "";

    [SerializeField]
    private AudioMixer mixer;

    private bool on = false;
    public bool On {
        set{
            on = value;
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        Global.soundManager = GetComponent<SoundManager>();

        SetVolume("Master",PlayerPrefs.GetFloat("MasterVolume",0f));
        SetVolume("BGM",PlayerPrefs.GetFloat("BGMVolume",0f));
        SetVolume("SFX",PlayerPrefs.GetFloat("SFXVolume",0f));

        PlayBGM("Lobby");
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayBGM(string name){
        if(name == currentBGM) return;
        if(currentBGM != ""){
            StartCoroutine(StartFade(bgmList[currentBGM],1f,0f));
        }
        if(bgmList.ContainsKey(name)){
            bgmList[name].Play();
            StartCoroutine(StartFade(bgmList[name],1f,1f));
            currentBGM = name;
        }
    }

    public static IEnumerator StartFade(AudioSource audioSource, float duration, float targetVolume)
    {
        float currentTime = 0;
        float start = audioSource.volume;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(start, targetVolume, currentTime / duration);
            yield return null;
        }
        if(targetVolume == 0f) audioSource.Stop();
        yield break;
    }

    public void SetVolume(string group,float volume){
        if(volume == -40f) mixer.SetFloat(group,-80f);
        else mixer.SetFloat(group,volume);
    }

    public void Play(string name){
        Play(name,"SFX");
    }
    public void Play(string name,string type){
        if(on){
            if(type=="SFX"){
                if(name!=null){
                    if(list.ContainsKey(name)){
                        list[name].Play();
                    }
                }
            }
        }
        
    }
}
