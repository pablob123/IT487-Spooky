using UnityEngine;
using System.Collections;

public class PlayerInv : MonoBehaviour
{
    public InventoryManager inventoryManager;

    public AudioClip pickupSound;
    public AudioSource pickupAudio;

    public ObjectiveManager objectiveManager;

    public DialogueManager dialogueManager;

    public GameObject ambushTrigger;

    private GameObject itemInRange = null;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && itemInRange != null)
        {
            string itemName = itemInRange.name;

            if (itemName == "Key")
            {
                inventoryManager.AddKey(1);
                Debug.Log("Keys: " + inventoryManager.GetKeyCount());

                if (objectiveManager != null)
                {
                    objectiveManager.KeyCollected();
                }

                if (ambushTrigger != null)
                {
                    ambushTrigger.SetActive(true);
                    Debug.Log("AMBUSH TRIGGER ACTIVATED!");
                }

                StartCoroutine(PickupDialogue());
            }

            itemInRange.SetActive(false);
            itemInRange = null;
        }
    }

    private IEnumerator PickupDialogue()
    {
        if (pickupAudio != null && pickupSound != null)
        {
            pickupAudio.PlayOneShot(pickupSound);

            yield return new WaitForSeconds(
                pickupSound.length / Mathf.Max(
                    Mathf.Abs(pickupAudio.pitch), 0.01f)
            );
        }
        else
        {
            Debug.LogWarning("Pickup Audio or Pickup Sound is missing!");
        }

        if (dialogueManager != null)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "I need to get out of here and head back home."
                },
                false
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            itemInRange = collision.gameObject;
            Debug.Log("Press E to interact");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            itemInRange = null;
        }
    }
}