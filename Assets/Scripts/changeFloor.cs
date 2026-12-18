using UnityEngine;

public class changeFloor : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string floor;

    // 0 = floor1-floor2
    // 1 = floor2-floor1
    // 2 = floor1-basement
    // 3 = basement-floor1
    // 4 = floor2-attic
    // 5 = attic-floor2

    [SerializeField]
    private int floorChangeVal;

    public string InteractionPrompt
    {
        get
        {
            if (floorChangeVal == 4)
            {
                if (PlayerManager.Instance.atticUnlocked)
                    return "E to Climb";

                if (PlayerManager.Instance.hasAtticKey)
                    return "E to Unlock Attic";

                return "Attic is Locked";
            }

            if (floorChangeVal == 5)
                return "E to Climb Down";

            return "";
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (floorChangeVal == 4 || floorChangeVal == 5)
            return;

        PlayerManager.Instance.floorChange(floor, floorChangeVal);
    }

    public bool Interact(Interactor interactor)
    {
        if (floorChangeVal == 4)
        {
            if (!PlayerManager.Instance.atticUnlocked)
            {
                if (!PlayerManager.Instance.hasAtticKey)
                    return false;

                PlayerManager.Instance.hasAtticKey = false;
                PlayerManager.Instance.atticUnlocked = true;

                HouseDialogueManager dialogue =
                    FindFirstObjectByType<HouseDialogueManager>();

                if (dialogue != null)
                {
                    dialogue.SetObjective(
                        PlayerManager.safeUnlocked
                        ? "Pick up the crowbar"
                        : "Unlock the safe"
                    );
                }

                Debug.Log("Attic unlocked.");

                return true;
            }

            PlayerManager.Instance.floorChange(floor, floorChangeVal);

            return true;
        }

        if (floorChangeVal == 5)
        {
            PlayerManager.Instance.floorChange(floor, floorChangeVal);

            return true;
        }

        return false;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}