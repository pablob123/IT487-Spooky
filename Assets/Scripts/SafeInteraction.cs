using UnityEngine;

public class SafeInteraction : MonoBehaviour, IInteractable
{
    public Sprite closedSprite;
    public Sprite openSprite;

    public GameObject crowbar;

    private SpriteRenderer spriteRenderer;

    public string InteractionPrompt =>
        !PlayerManager.safeUnlocked ? "E to Inspect" :
        PlayerManager.Instance != null &&
        !PlayerManager.Instance.hasCrowbar ? "E to Pick Up" : "";

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }

    public bool Interact(Interactor interactor)
    {
        if (HouseDialogueManager.IsDialogueActive ||
            PlayerManager.Instance == null)
            return false;

        if (PlayerManager.safeUnlocked)
        {
            if (PlayerManager.Instance.hasCrowbar)
                return false;

            PlayerManager.Instance.hasCrowbar = true;

            HouseDialogueManager dialogue =
                FindFirstObjectByType<HouseDialogueManager>();

            if (dialogue != null)
            {
                dialogue.SetObjective(
                    "Remove the wooden boards from the front door"
                );
            }

            InventoryUI inventory =
                FindFirstObjectByType<InventoryUI>(
                    FindObjectsInactive.Include
                );

            if (inventory != null)
                inventory.equippedSlot = 5;

            ItemPickupAudio pickupAudio =
                interactor.GetComponentInChildren<ItemPickupAudio>();

            if (pickupAudio != null)
                pickupAudio.PlayPickupSound();

            if (ItemNotification.Instance != null)
                ItemNotification.Instance.ShowItem("Crowbar");

            UpdateSprite();

            return true;
        }

        SafeUI safeUI = FindFirstObjectByType<SafeUI>(
            FindObjectsInactive.Include
        );

        if (safeUI == null)
            return false;

        safeUI.OpenSafe(this);

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }

    public void UpdateSprite()
    {
        spriteRenderer.sprite = PlayerManager.safeUnlocked
            ? openSprite
            : closedSprite;

        crowbar.SetActive(
            PlayerManager.safeUnlocked &&
            PlayerManager.Instance != null &&
            !PlayerManager.Instance.hasCrowbar
        );
    }
}