using UnityEngine;
using UnityEngine.UI;

public class CrowbarProgressUI : MonoBehaviour
{
    public Slider progressBar;

    private BoardedExit boardedExit;

    void LateUpdate()
    {
        if (boardedExit == null)
            boardedExit = FindFirstObjectByType<BoardedExit>();

        if (boardedExit == null)
        {
            progressBar.gameObject.SetActive(false);
            return;
        }

        float progress = boardedExit.RemovalProgress;

        progressBar.gameObject.SetActive(progress > 0f);
        progressBar.value = progress;
    }
}