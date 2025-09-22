using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadSceneManager : MonoBehaviour
{
    public string nextScene = "DataLoad";
    [SerializeField]    
    private RectTransform progressBar;

    [SerializeField]
    private TextMeshProUGUI progressText;

    private float amount = 0f;

    private void Start()
    {
        if(nextScene == "Town") LoadStart();
    }

    public void LoadStart(){
        StartCoroutine(LoadScene());
    }

    //     //SceneManager.LoadScene(nextScene);
    //     //StartCoroutine(LoadScene());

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
            progressBar.sizeDelta = new Vector2(amount*800f, 50f);
            progressText.text = ((amount * 100)).ToString("F2") + "%";
        }
    }
}