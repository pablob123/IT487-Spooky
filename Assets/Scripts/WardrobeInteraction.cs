using UnityEngine;

public class WardrobeInteraction : MonoBehaviour, IInteractable
{
    private bool isHiding = false;

    private PlayerMovement hiddenPlayer;

    public string InteractionPrompt =>
        isHiding ? "" : "E to Hide";

    public bool Interact(Interactor interactor)
    {
        PlayerMovement player = interactor.GetComponent<PlayerMovement>();
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();

        if (!isHiding)
        {
            HouseMonsterAI monster =
                FindFirstObjectByType<HouseMonsterAI>();

            if (monster != null)
                monster.WitnessWardrobeEntry(this);
        }

        isHiding = !isHiding;

        player.isHidden = isHiding;
        player.isMovementLocked = isHiding;
        sprite.enabled = !isHiding;

        hiddenPlayer = isHiding ? player : null;

        return true;
    }

    public PlayerMovement ForcePlayerOut()
    {
        if (!isHiding || hiddenPlayer == null)
            return null;

        PlayerMovement player = hiddenPlayer;

        isHiding = false;
        player.isHidden = false;
        player.isMovementLocked = false;

        player.GetComponent<SpriteRenderer>().enabled = true;

        hiddenPlayer = null;

        Debug.Log("Monster pulled player out of wardrobe.");

        return player;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}