using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Loading : MonoBehaviour
{
    [SerializeField] private Image loadingBar;
    [SerializeField] private Text loadingText;
    private float currentFill = 0;
    private void Start()
    {
        StartCoroutine(LoadScence());
    }
    IEnumerator LoadScence()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("GamePlayeScence");
        asyncLoad.allowSceneActivation = false;

        float timer = 0f;
        float minLoadingTime = 3f;

        while (!asyncLoad.isDone)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            currentFill = Mathf.MoveTowards(
                currentFill,
                progress,
                0.3f * Time.deltaTime
            );

            loadingBar.fillAmount = currentFill;
            loadingText.text = $"{currentFill * 100:0}%";

            if (asyncLoad.progress >= 0.9f &&
                currentFill >= 0.99f &&
                timer >= minLoadingTime)
            {
                loadingBar.fillAmount = 1;
                loadingText.text = "100%";

                yield return new WaitForSeconds(0.5f);

                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
