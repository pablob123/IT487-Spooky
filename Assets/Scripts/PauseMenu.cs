using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject controlsPanel;

    public static bool IsPaused = false;

    void Start()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (controlsPanel.activeSelf)
            {
                CloseControls();
            }
            else if (IsPaused)
            {
                ResumeGame();
            }
            else if (!SafeUI.IsOpen &&
                     !InventoryToggle.IsOpen &&
                     !HouseDialogueManager.IsDialogueActive &&
                     PlayerManager.Instance != null &&
                     !PlayerManager.Instance.endingStarted)
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        pausePanel.SetActive(true);
        controlsPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    public void OpenControls()
    {
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }
    public void ReturnToMainMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        PlayerManager.ResetSafePuzzle();

        HouseGameOver.retryFromBreaker = false;
        HouseGameOver.retryFromMonster = false;

        if (HouseMonsterManager.Instance != null)
            Destroy(HouseMonsterManager.Instance.gameObject);

        if (PlayerManager.Instance != null)
            Destroy(PlayerManager.Instance.gameObject);

        Destroy(gameObject);

        SceneManager.LoadScene("MainMenu");
    }
}