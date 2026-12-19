using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BoardedExit : MonoBehaviour, IInteractable
{
    public GameObject woodenBoards;
    private Slider progressBar;

    public float removalTime = 3f;
    public float interactionDistance = 1.5f;

    private float holdTimer = 0f;
    private InventoryUI inventory;

    public float RemovalProgress => holdTimer / removalTime;

    public string InteractionPrompt
    {
        get
        {
            if (PlayerManager.Instance == null)
                return "";

            if (PlayerManager.Instance.boardsRemoved)
                return "E to Open Door";

            if (PlayerManager.Instance.mainGameStarted &&
                PlayerManager.Instance.hasCrowbar &&
                inventory != null &&
                inventory.equippedSlot == 5)
                return "Hold F to Remove";

            return "E to Inspect";
        }
    }

    void Start()
    {
        inventory = FindFirstObjectByType<InventoryUI>(
            FindObjectsInactive.Include);

        foreach (Slider slider in
            FindObjectsByType<Slider>(FindObjectsInactive.Include))
        {
            if (slider.gameObject.name == "CrowbarProgress" &&
                slider.transform.parent.gameObject.activeInHierarchy)
            {
                progressBar = slider;
                progressBar.gameObject.SetActive(false);
                break;
            }
        }

        if (progressBar == null)
            Debug.LogError("Crowbar progress bar NOT FOUND!");
        else
            Debug.Log("Crowbar progress bar FOUND!");
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("P key detected.");

            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.mainGameStarted = true;
                PlayerManager.Instance.hasCrowbar = true;
                PlayerManager.Instance.boardsRemoved = false;

                if (inventory != null)
                    inventory.equippedSlot = 5;
                else
                    Debug.LogError("InventoryUI is missing!");

                holdTimer = 0f;

                Debug.Log("Crowbar testing mode activated.");
            }
            else
            {
                Debug.LogError("PlayerManager is missing!");
            }
        }
#endif

        if (PlayerManager.Instance == null)
            return;

        woodenBoards.SetActive(
            PlayerManager.Instance.mainGameStarted &&
            !PlayerManager.Instance.boardsRemoved
        );

        if (CanUseCrowbar() && Input.GetKey(KeyCode.F))
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= removalTime)
                RemoveBoards();
        }
        else
        {
            holdTimer = 0f;
        }

        if (progressBar != null)
        {
            progressBar.value = RemovalProgress;
            progressBar.gameObject.SetActive(holdTimer > 0f);
        }
    }

    private bool CanUseCrowbar()
    {
        if (!PlayerManager.Instance.mainGameStarted ||
            PlayerManager.Instance.boardsRemoved ||
            !PlayerManager.Instance.hasCrowbar ||
            inventory == null ||
            inventory.equippedSlot != 5 ||
            InventoryToggle.IsOpen ||
            SafeUI.IsOpen ||
            HouseDialogueManager.IsDialogueActive)
            return false;

        PlayerMovement player =
            FindFirstObjectByType<PlayerMovement>();

        if (player == null ||
            player.isMovementLocked ||
            player.isHidden)
            return false;

        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health == null || health.currentHealth <= 0)
            return false;

        Vector2 direction =
            transform.position - player.transform.position;

        if (direction.magnitude > interactionDistance)
            return false;

        if (Vector2.Dot(
            player.lastMoveDirection.normalized,
            direction.normalized) < 0.5f)
            return false;

        return true;
    }

    private void RemoveBoards()
    {
        PlayerManager.Instance.boardsRemoved = true;

        woodenBoards.SetActive(false);

        holdTimer = 0f;

        HouseDialogueManager dialogue =
            FindFirstObjectByType<HouseDialogueManager>();

        if (dialogue != null)
            dialogue.SetObjective("Escape through the front door");

        Debug.Log("Wooden boards removed.");
    }

    public bool Interact(Interactor interactor)
    {
        if (HouseDialogueManager.IsDialogueActive ||
            PlayerManager.Instance == null)
            return false;

        HouseDialogueManager dialogue =
            FindFirstObjectByType<HouseDialogueManager>();

        if (dialogue == null)
            return false;

        if (!PlayerManager.Instance.mainGameStarted)
        {
            dialogue.StartDialogue(new string[]
            {
                "No need to go back outside."
            });

            return true;
        }

        if (PlayerManager.Instance.boardsRemoved)
        {
            if (HouseMonsterManager.Instance != null)
            {
                HouseMonsterManager.Instance.monsterUnlocked = false;
                HouseMonsterManager.Instance.DespawnMonster();
            }

            dialogue.SetObjective("???");

            PlayerManager.Instance.StartCoroutine(
                PlayerManager.Instance.EnterHallway());

            return true;
        }

        dialogue.StartDialogue(new string[]
        {
            "The door is boarded shut.",
            "I need something to remove the wooden boards."
        });

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}