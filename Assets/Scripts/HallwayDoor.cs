using UnityEngine;

public class HallwayDoor : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "E to Open";

    public bool Interact(Interactor interactor)
    {
        if (PlayerManager.Instance == null)
            return false;

        PlayerManager.Instance.StartCoroutine(
            PlayerManager.Instance.ReturnToHouse());

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}