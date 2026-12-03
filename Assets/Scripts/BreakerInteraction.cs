
using UnityEngine;
using TMPro;

public class BreakerInteraction : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "E to Inspect";

    public static bool hasInspected = false;

    public bool Interact(Interactor interactor)
    {
        if (!KitchenTrigger.powerOut)
            return false;

        if (hasInspected)
            return false;

        GameObject houseCanvas = GameObject.Find("HouseCanvas");

        HouseDialogueManager dialogueManager =
            houseCanvas.GetComponent<HouseDialogueManager>();

        if (dialogueManager.dialoguePanel.activeSelf)
            return false;

        hasInspected = true;

        BreakerScare scare = FindFirstObjectByType<BreakerScare>();

        if (scare != null)
            scare.PlayScare();

        dialogueManager.StartDialogue(new string[]
        {
            "It's not working.",
            "Looks like one of the fuses is blown.",
            "There might be a replacement somewhere in the house."
        });

        dialogueManager.objectiveText.GetComponent<TMP_Text>().text =
            "Objective: Find a replacement fuse";

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}
