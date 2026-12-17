using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeEffect : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1.5f;
    public string nextSceneName = "ActualGame";

    void Start()
    {
            fadeImage.gameObject.SetActive(true);
            fadeImage.color = new Color(0, 0, 0, 1);
            StartCoroutine(FadeFromBlack());
    }

    public void OnStartGame()
    {
        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad()
    {
        yield return FadeToBlack();
        SceneManager.LoadScene(nextSceneName);
    }

    public IEnumerator FadeToBlack()
    {
        float t = 0;
        Color c = fadeImage.color;
        while (t < 1)
        {
            t += Time.deltaTime / fadeDuration;
            c.a = Mathf.Lerp(0, 1, t);
            fadeImage.color = c;
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 1);
    }

    public IEnumerator FadeFromBlack()
    {
        float t = 0;
        Color c = fadeImage.color;
        while (t < 1)
        {
            t += Time.deltaTime / fadeDuration;
            c.a = Mathf.Lerp(1, 0, t);
            fadeImage.color = c;
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 0);
    }
}