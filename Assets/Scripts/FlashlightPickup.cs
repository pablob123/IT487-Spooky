using UnityEngine;

public class FlashlightPickup : MonoBehaviour, IInteractable 
{
    public string InteractionPrompt => "Press E for Flashlight";

    public bool Interact(Interactor interactor)
    {
        FlashlightController flashlight = interactor.GetComponentInChildren<FlashlightController>();
        if (flashlight != null)
        {
            flashlight.hasFlashlight = true;
        }

        Destroy(gameObject);
        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}
