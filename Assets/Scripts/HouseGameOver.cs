using UnityEngine;
using UnityEngine.SceneManagement;

public class HouseGameOver : MonoBehaviour
{
    public GameObject gameOverPanel;

    public bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // Find and lock the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.GetComponent<PlayerMovement>().isMovementLocked = true;

            Interactor interactor = player.GetComponent<Interactor>();

            if (interactor != null)
                interactor.enabled = false;
        }

        // Stop dialogue from interfering with Game Over
        HouseDialogueManager dialogueManager =
            GetComponent<HouseDialogueManager>();

        if (dialogueManager != null)
        {
            dialogueManager.StopAllCoroutines();
            dialogueManager.dialoguePanel.SetActive(false);
            dialogueManager.objectiveText.SetActive(false);
            dialogueManager.enabled = false;

            if (dialogueManager.typingAudio != null)
                dialogueManager.typingAudio.Stop();
        }

        // Display Game Over
        gameOverPanel.SetActive(true);
    }

    public void RestartHouse()
    {
        // Remove the persistent player
        if (PlayerManager.Instance != null)
        {
            Destroy(PlayerManager.Instance.gameObject);
        }

        // Remove the persistent HouseCanvas
        Destroy(gameObject);

        // Reload the beginning of the house
        SceneManager.LoadScene("House");
    }
}