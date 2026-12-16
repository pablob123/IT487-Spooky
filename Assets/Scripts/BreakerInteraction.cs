using UnityEngine;
using UnityEngine.Rendering.Universal;
using TMPro;
using System.Collections;

public class BreakerInteraction : MonoBehaviour, IInteractable
{
    public string InteractionPrompt =>
        !KitchenTrigger.powerOut || hasRepaired ? "" :
        FlashlightPickup.hasFuse ? "E to Repair" :
        hasInspected ? "" : "E to Inspect";

    public static bool hasInspected = false;
    public static bool hasRepaired = false;

    public bool Interact(Interactor interactor)
    {
        if (!KitchenTrigger.powerOut || hasRepaired)
            return false;

        GameObject houseCanvas = GameObject.Find("HouseCanvas");

        HouseDialogueManager dialogueManager =
            houseCanvas.GetComponent<HouseDialogueManager>();

        if (dialogueManager.dialoguePanel.activeSelf)
            return false;

        if (FlashlightPickup.hasFuse)
        {
            hasRepaired = true;
            FlashlightPickup.hasFuse = false;

            StartCoroutine(RestorePower(dialogueManager, interactor));

            return true;
        }

        if (hasInspected)
            return false;

        hasInspected = true;

        BreakerScare scare = FindFirstObjectByType<BreakerScare>();

        if (scare != null)
            scare.PlayScare();

        dialogueManager.StartDialogue(new string[]
        {
            "It's not working.",
            "Looks like one of the fuses is blown.",
            "I remember having a spare fuse in my office."
        });

        dialogueManager.objectiveText.GetComponent<TMP_Text>().text =
            "Objective: Find a replacement fuse in the office";

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }

    IEnumerator RestorePower(
        HouseDialogueManager dialogueManager,
        Interactor interactor)
    {
        Light2D houseLight = GameObject.Find("HouseLight")
            .GetComponent<Light2D>();

        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance.DespawnMonster();
        }

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.3f);

        houseLight.intensity = 0.05f;
        yield return new WaitForSeconds(0.4f);

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.2f);

        houseLight.intensity = 0.05f;
        yield return new WaitForSeconds(0.3f);

        houseLight.intensity = 1f;

        KitchenTrigger.powerOut = false;

        Transform playerLight = interactor.transform.Find("PlayerLight");

        if (playerLight != null)
            playerLight.gameObject.SetActive(false);

        dialogueManager.StartDialogue(new string[]
        {
            "There we go.",
            "Hopefully that holds."
        });

        dialogueManager.objectiveText.SetActive(false);

        gameObject.layer = LayerMask.NameToLayer("Default");
    }
}