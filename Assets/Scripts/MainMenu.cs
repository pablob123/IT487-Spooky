using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public CanvasGroup fadePanel;
    public float fadeDuration = 2f;

    public GameObject controlsPanel;
    public GameObject titleText;
    public GameObject startButton;
    public GameObject controlsButton;
    public GameObject quitButton;

    public void StartGame()
    {
        PlayerManager.ResetSafePuzzle();

        StartCoroutine(FadeOut());
    }

    public void OpenControls()
    {
        titleText.SetActive(false);
        startButton.SetActive(false);
        controlsButton.SetActive(false);
        quitButton.SetActive(false);

        controlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        controlsPanel.SetActive(false);

        titleText.SetActive(true);
        startButton.SetActive(true);
        controlsButton.SetActive(true);
        quitButton.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator FadeOut()
    {
        fadePanel.blocksRaycasts = true;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            fadePanel.alpha = Mathf.Clamp01(timer / fadeDuration);

            yield return null;
        }

        fadePanel.alpha = 1f;

        SceneManager.LoadScene("StartingScene");
    }
}