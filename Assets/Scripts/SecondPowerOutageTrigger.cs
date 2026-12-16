using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class SecondPowerOutageTrigger : MonoBehaviour
{
    public static bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (!BreakerInteraction.hasRepaired)
            return;

        if (KitchenTrigger.powerOut || hasTriggered)
            return;

        if (HouseDialogueManager.IsDialogueActive)
            return;

        hasTriggered = true;
        KitchenTrigger.powerOut = true;

        Light2D houseLight = GameObject.Find("HouseLight")
            .GetComponent<Light2D>();

        GameObject playerLight = collision.transform
            .Find("PlayerLight").gameObject;

        PlayerMovement playerMovement =
            collision.GetComponent<PlayerMovement>();

        playerMovement.isMovementLocked = true;

        StartCoroutine(PowerOutage(houseLight, playerLight));
    }

    IEnumerator PowerOutage(
        Light2D houseLight,
        GameObject playerLight)
    {
        houseLight.intensity = 0.125f;
        yield return new WaitForSeconds(0.2f);

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.3f);

        houseLight.intensity = 0.125f;
        yield return new WaitForSeconds(0.2f);

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.4f);

        houseLight.intensity = 0.05f;
        playerLight.SetActive(true);

        Debug.Log("Second power outage triggered.");

        yield return new WaitForSeconds(1f);

        HouseDialogueManager dialogueManager =
            GameObject.Find("HouseCanvas")
                .GetComponent<HouseDialogueManager>();

        dialogueManager.StartMonsterDialogue();
    }
}