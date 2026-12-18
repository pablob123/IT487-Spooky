using UnityEngine;

public class PlacedCandle : MonoBehaviour, IInteractable
{
    public GameObject candleLight;

    public bool isLit = false;
    public int remainingUses = 3;

    // NEW: Only unlit candles can be picked up
    public string InteractionPrompt =>
        isLit || remainingUses <= 0 ? "" : "E to Pick Up";

    void Start()
    {
        candleLight.SetActive(false);
    }

    public void Ignite()
    {
        if (remainingUses <= 0)
            return;

        isLit = true;
        candleLight.SetActive(true);
    }

    public void Extinguish()
    {
        if (!isLit)
            return;

        isLit = false;
        candleLight.SetActive(false);

        remainingUses--;

        if (remainingUses <= 0)
            Destroy(gameObject);
    }

    public bool Interact(Interactor interactor)
    {
        if (isLit || remainingUses <= 0 ||
            PlayerManager.Instance == null ||
            HouseDialogueManager.IsDialogueActive)
            return false;

        PlayerManager.Instance.candleUses.Add(remainingUses);

        InventoryUI inventory = FindAnyObjectByType<InventoryUI>(
            FindObjectsInactive.Include);

        if (inventory != null)
            inventory.equippedSlot = 3;

        ItemPickupAudio pickupAudio =
            interactor.GetComponentInChildren<ItemPickupAudio>();

        if (pickupAudio != null)
            pickupAudio.PlayPickupSound();

        Destroy(gameObject);

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}