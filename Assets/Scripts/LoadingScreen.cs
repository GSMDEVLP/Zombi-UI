using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
     [Header("UI")]
    [SerializeField] private Slider progressBar;          
    [SerializeField] private TextMeshProUGUI percentText; 

    private string sceneToLoad = "MainMenu";


    private void Start()
    {
        progressBar.value = 0f;
        StartCoroutine(LoadScene());
    }

    private IEnumerator LoadScene()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneToLoad);
        op.allowSceneActivation = false;

        float displayed = 0f;

        while (!op.isDone)
        {
            float target = Mathf.Clamp01(op.progress / 0.9f); 

            displayed = Mathf.MoveTowards(displayed, target, Time.deltaTime);
            progressBar.value = displayed;
            if (percentText) percentText.text = Mathf.RoundToInt(displayed * 100f) + "%";

            if (displayed >= 1f - 0.0001f)
            {
                yield return new WaitForSeconds(0.15f);
                op.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
