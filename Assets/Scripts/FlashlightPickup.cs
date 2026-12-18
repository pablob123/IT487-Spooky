using UnityEngine;
using TMPro;

public class FlashlightPickup : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "E to Pick Up";

    public static bool hasFuse = false;

    void Start()
    {
        if (!BreakerInteraction.hasInspected)
        {
            gameObject.SetActive(false);
            return;
        }

        if (hasFuse || BreakerInteraction.hasRepaired)
            Destroy(gameObject);
    }

    public bool Interact(Interactor interactor)
    {
        if (!BreakerInteraction.hasInspected || hasFuse)
            return false;

        GameObject houseCanvas = GameObject.Find("HouseCanvas");

        HouseDialogueManager dialogueManager =
            houseCanvas.GetComponent<HouseDialogueManager>();

        if (HouseDialogueManager.IsDialogueActive)
            return false;

        FlashlightController flashlight =
            interactor.GetComponentInChildren<FlashlightController>();

        if (flashlight == null)
            return false;

        flashlight.hasFlashlight = true;

        hasFuse = true;

        dialogueManager.StartPickupDialogue(new string[]
        {
            "A flashlight. This should help.",
            "There's a spare fuse here too.",
            "I should head back to the basement."
        });

        dialogueManager.objectiveText.GetComponent<TMP_Text>().text =
            "Objective: Restore the power";

        Destroy(gameObject);
        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}