using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DataLoader : MonoBehaviour
{
    public GameObject dataObject;
    private Data data;
    private Info info;
    private bool loadScene = false;


    public static string nextScene = "GameLoad";
    [SerializeField]    
    private RectTransform progressBar;

    [SerializeField]
    private TextMeshProUGUI progressText,loadNameText;

    private float amount = 0f;
    private float textTime = 0f;


    void Start()
    {
        data = dataObject.GetComponent<Data>();
        info = dataObject.GetComponent<Info>();
        
    }

    void Update(){
        
        if(data.loaded && info.loaded && !this.loadScene){
            
            this.loadScene=true;
            
            StartCoroutine(LoadScene());
        }
    }
    public void SetName(string text){
        
        this.loadNameText.text = text;
      
    }
    public void SetName(bool forced = false){
        float now  = Time.time;
        if(now - textTime > 5f || forced) {
            this.loadNameText.text = Str.LocalizedStr("Tips","tips"+Random.Range(0,11).ToString());
            textTime = now;
        }
    }
    public void SetProgress(float progress){
        progressBar.sizeDelta = new Vector2(progress*800f, 50f);
        progressText.text = ((progress * 100)).ToString("F2") + "%";
    }

    IEnumerator LoadScene()
    {
        yield return null;
        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false;
        float timer = 0.0f;
        while (!op.isDone)
        {
            yield return null;
            timer += Time.deltaTime;
            if (op.progress < 0.9f)
            {
                amount = Mathf.Lerp(amount, op.progress, timer);
                if (amount >= op.progress)
                {
                    timer = 0f;
                }
            }
            else
            {
                amount = Mathf.Lerp(amount, 1f, timer);
                if (amount == 1.0f)
                {
                    op.allowSceneActivation = true;
                    yield break;
                }
            }
            SetProgress(amount);
        }
    }
}
