using UnityEngine;
using System.Collections;

public class BedInteraction : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "E to Sleep";
    public static bool hasSlept = false;
    public CanvasGroup fadePanel;
    public GameObject objectiveText;
    public float fadeDuration = 2f;
    public AudioSource knockingAudio;
    private HouseDialogueManager dialogueManager;

    void Start()
    {
        if (hasSlept)
        {
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }

    public bool Interact(Interactor interactor)
    {
        if (hasSlept)
            return false;

        GameObject houseCanvas = GameObject.Find("HouseCanvas");

        fadePanel = houseCanvas.transform.Find("FadePanel")
            .GetComponent<CanvasGroup>();

        objectiveText = houseCanvas.transform.Find("ObjectiveText")
            .gameObject;

        dialogueManager = houseCanvas.GetComponent<HouseDialogueManager>();

        hasSlept = true;

        gameObject.layer = LayerMask.NameToLayer("Default");

        Debug.Log("Player went to sleep");

        PlayerMovement playerMovement =
            interactor.GetComponent<PlayerMovement>();

        playerMovement.isMovementLocked = true;

        objectiveText.SetActive(false);

        interactor.GetComponentInChildren<InteractionPromptUI>().Close();
        interactor.enabled = false;

        StartCoroutine(SleepSequence());

        return true;
    }

    public bool HoldInteract(Interactor interactor)
    {
        return false;
    }

    IEnumerator SleepSequence()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadePanel.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        fadePanel.alpha = 1f;

        yield return new WaitForSeconds(3f);

        knockingAudio.Play();

        yield return new WaitWhile(() => knockingAudio.isPlaying);

        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadePanel.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        fadePanel.alpha = 0f;

        dialogueManager.StartWakeUpDialogue();
    }
}