using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DrawerInteraction : MonoBehaviour, IInteractable
{
    public enum DrawerItem
    {
        Empty,
        Bandage,
        Candle,
        Lighter
    }

    public DrawerItem containedItem;

    // Remember searched drawers across floors
    private static HashSet<string> searchedDrawers =
        new HashSet<string>();

    private string drawerID;

    void Start()
    {
        drawerID = SceneManager.GetActiveScene().name
            + "_" + transform.position;
    }

    public string InteractionPrompt =>
        searchedDrawers.Contains(drawerID) ? "" : "E to Search";

    public bool Interact(Interactor interactor)
    {
        if (searchedDrawers.Contains(drawerID))
            return false;

        if (HouseDialogueManager.IsDialogueActive)
            return false;

        if (!BreakerInteraction.hasInspected)
        {
            HouseDialogueManager dialogue =
                FindFirstObjectByType<HouseDialogueManager>();

            if (dialogue != null)
            {
                dialogue.StartDialogue(new string[]
                {
                    "I don't need anything from there right now."
                });
            }

            return true;
        }

        if (PlayerManager.Instance == null)
            return false;

        InventoryUI inventory = FindFirstObjectByType<InventoryUI>(
            FindObjectsInactive.Include);

        switch (containedItem)
        {
            case DrawerItem.Bandage:
                PlayerManager.Instance.bandageAmount++;
                if (inventory != null)
                    inventory.equippedSlot = 2;

                break;

            case DrawerItem.Candle:
                PlayerManager.Instance.candleUses.Add(3); if (inventory != null)
                    inventory.equippedSlot = 3;

                break;

            case DrawerItem.Lighter:
                PlayerManager.Instance.hasLighter = true;

                if (inventory != null)
                    inventory.equippedSlot = 4;

                break;
        }

        if (containedItem != DrawerItem.Empty)
        {
            ItemPickupAudio pickupAudio =
                interactor.GetComponentInChildren<ItemPickupAudio>();

            if (pickupAudio != null)
                pickupAudio.PlayPickupSound();
        }

        searchedDrawers.Add(drawerID);

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }

    public static void ResetDrawers()
    {
        searchedDrawers.Clear();
    }
}