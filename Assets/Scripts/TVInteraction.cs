using UnityEngine;

public class TVInteraction : MonoBehaviour, IInteractable
{
    public GameObject tvLight;

    public string InteractionPrompt => "E to Inspect";

    void Update()
    {
        tvLight.SetActive(
            PlayerManager.Instance != null &&
            PlayerManager.Instance.mainGameStarted &&
            !PlayerManager.Instance.endingStarted
        );
    }

    public bool Interact(Interactor interactor)
    {
        if (HouseDialogueManager.IsDialogueActive ||
            PlayerManager.Instance == null)
            return false;

        HouseMonsterAI monster =
            FindAnyObjectByType<HouseMonsterAI>();

        if (monster != null && monster.isChasing)
            return false;

        HouseDialogueManager dialogue =
            FindAnyObjectByType<HouseDialogueManager>();

        if (dialogue == null)
            return false;

        if (!PlayerManager.Instance.mainGameStarted)
        {
            dialogue.StartDialogue(new string[]
            {
                "There's nothing on TV."
            });

            return true;
        }

        PlayerManager.Instance.GenerateSafePuzzle();

        dialogue.StartTVDialogue(new string[]
        {
            PlayerManager.tvSymbols + "..."
        });

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }
}