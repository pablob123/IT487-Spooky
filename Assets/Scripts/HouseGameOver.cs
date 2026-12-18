using UnityEngine;
using UnityEngine.SceneManagement;

public class HouseGameOver : MonoBehaviour
{
    public GameObject gameOverPanel;

    public bool isGameOver = false;

    public static bool retryFromBreaker = false;
    public static bool retryFromMonster = false;
    public static Vector3 monsterCheckpointPosition;

    public void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        InventoryToggle inventory =
            GetComponent<InventoryToggle>();

        if (inventory != null)
            inventory.CloseInventory();

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.GetComponent<PlayerMovement>()
                .isMovementLocked = true;

            Interactor interactor =
                player.GetComponent<Interactor>();

            if (interactor != null)
                interactor.enabled = false;
        }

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

        gameOverPanel.SetActive(true);
    }

    public void RestartHouse()
    {
        retryFromMonster =
            PlayerManager.Instance != null &&
            PlayerManager.Instance.mainGameStarted;

        retryFromBreaker =
            !retryFromMonster &&
            BreakerInteraction.hasInspected;

        if (HouseMonsterManager.Instance != null)
        {
            Destroy(HouseMonsterManager.Instance.gameObject);
        }

        if (PlayerManager.Instance != null)
        {
            Destroy(PlayerManager.Instance.gameObject);
        }

        Destroy(gameObject);

        SceneManager.LoadScene("House");
    }
}