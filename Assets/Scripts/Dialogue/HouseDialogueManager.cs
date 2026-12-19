using UnityEngine;
using TMPro;
using System.Collections;

public class HouseDialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public GameObject objectiveText;

    public PlayerMovement playerMovement;

    public AudioSource typingAudio;
    public AudioClip typingSound;
    public float typingSpeed = 0.04f;

    [Header("Ending Fade")]
    public CanvasGroup fadePanel;
    public float fadeDuration = 3f;
    public float endingDelay = 1f;

    [Header("Monster Dialogue")]
    public float monsterPitch = 0.6f;
    public float monsterTypingSpeed = 0.07f;
    public Color monsterTextColor = new Color(0.8f, 0.2f, 0.2f);

    private Color originalTextColor;
    private float originalPitch;
    private bool monsterSpeaking = false;

    public string[] openingDialogue =
    {
        "What was that thing?",
        "Maybe I was just imagining things...",
        "I should go to bed and sleep this off."
    };

    public string[] wakeUpDialogue =
    {
        "What was that noise?",
        "I should go downstairs and check."
    };

    public string[] monsterDialogue =
    {
        "Did you really think it would be that easy?",
        "If you want to survive, you must find a way to escape this house.",
    };

    public string[] endingDialogue =
    {
    "Did you really think you could escape?",
    "There is no way out.",
    "You will be trapped here... forever."
    };

    private bool wakingUp = false;

    private string[] currentDialogue;
    private int currentLine = 0;
    private bool isTyping = false;
    private bool lockMovement;
    private bool openingFinished = false;
    private Coroutine typingCoroutine;

    private static HouseDialogueManager instance;

    private bool waitingForPickupAudio = false;

    public static bool IsDialogueActive =>
        instance != null &&
        (instance.waitingForPickupAudio ||
        (instance.dialoguePanel != null &&
        instance.dialoguePanel.activeSelf));

    public static bool IsTVDialogue = false;

    public static bool ShouldPauseMonster =>
        IsDialogueActive && !IsTVDialogue;

    public GameObject endingPanel;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        DrawerInteraction.ResetDrawers();

        originalTextColor = dialogueText.color;
        originalPitch = typingAudio.pitch;

        BedInteraction.hasSlept = false;
        KitchenTrigger.powerOut = false;

        SecondPowerOutageTrigger.hasTriggered = false;

        BreakerInteraction.hasInspected = false;
        BreakerScare.hasPlayed = false;

        BreakerInteraction.hasRepaired = false;
        FlashlightPickup.hasFuse = false;

        dialoguePanel.SetActive(false);
        objectiveText.SetActive(false);

        if (HouseGameOver.retryFromMonster)
        {
            HouseGameOver.retryFromMonster = false;
            HouseGameOver.retryFromBreaker = false;

            StartCoroutine(RestoreMonsterCheckpoint());

            return;
        }

        if (HouseGameOver.retryFromBreaker)
        {
            HouseGameOver.retryFromBreaker = false;

            StartCoroutine(RestoreBreakerCheckpoint());

            return;
        }

        StartDialogue(openingDialogue);
    }

    IEnumerator RestoreMonsterCheckpoint()
    {
        BedInteraction.hasSlept = true;
        KitchenTrigger.powerOut = true;

        BreakerInteraction.hasInspected = true;
        BreakerScare.hasPlayed = true;
        BreakerInteraction.hasRepaired = true;

        SecondPowerOutageTrigger.hasTriggered = true;

        FlashlightPickup.hasFuse = false;

        openingFinished = true;

        playerMovement.isMovementLocked = true;

        yield return null;

        PlayerManager.Instance.mainGameStarted = true;

        PlayerManager.Instance.GenerateSafePuzzle();

        PlayerManager.Instance.hasAtticKey = false;
        PlayerManager.Instance.atticUnlocked = false;

        GameObject houseLight = GameObject.Find("HouseLight");

        if (houseLight != null)
        {
            houseLight.GetComponent<
                UnityEngine.Rendering.Universal.Light2D>()
                .intensity = 0.05f;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position =
                HouseGameOver.monsterCheckpointPosition;

            player.transform.position = new Vector3(-3f, -4f, 0f);

            playerMovement =
                player.GetComponent<PlayerMovement>();

            Transform playerLight =
                player.transform.Find("PlayerLight");

            if (playerLight != null)
                playerLight.gameObject.SetActive(true);

            // Restore flashlight
            FlashlightController flashlight =
                player.GetComponentInChildren<
                    FlashlightController>(true);

            if (flashlight != null)
                flashlight.hasFlashlight = true;

            Interactor interactor =
                player.GetComponent<Interactor>();

            if (interactor != null)
                interactor.enabled = true;

            playerMovement.isMovementLocked = false;
        }

        // Restore main objective
        objectiveText.GetComponent<TMP_Text>().text =
            "Objective: Escape the house";

        objectiveText.SetActive(true);

        // Monster starts in basement
        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance.RespawnMonster();
        }

        Debug.Log("Second checkpoint restored.");
    }

    IEnumerator RestoreBreakerCheckpoint()
    {
        BedInteraction.hasSlept = true;
        KitchenTrigger.powerOut = true;
        BreakerInteraction.hasInspected = true;
        BreakerScare.hasPlayed = true;

        BreakerInteraction.hasRepaired = false;
        FlashlightPickup.hasFuse = false;

        openingFinished = true;

        playerMovement.isMovementLocked = true;

        yield return null;

        PlayerManager.Instance.floorChange(
            "House Basement", 2
        );

        while (UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().name != "House Basement")
        {
            yield return null;
        }

        yield return null;
        yield return null;

        // Restore darkness
        GameObject houseLight = GameObject.Find("HouseLight");

        if (houseLight != null)
        {
            houseLight.GetComponent<
                UnityEngine.Rendering.Universal.Light2D>()
                .intensity = 0.05f;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position = new Vector3(-3f, -4f, 0f);

            playerMovement =
                player.GetComponent<PlayerMovement>();

            Transform playerLight =
                player.transform.Find("PlayerLight");

            if (playerLight != null)
                playerLight.gameObject.SetActive(true);

            FlashlightController flashlight =
                player.GetComponentInChildren<
                    FlashlightController>(true);

            if (flashlight != null)
                flashlight.hasFlashlight = false;

            Interactor interactor =
                player.GetComponent<Interactor>();

            if (interactor != null)
                interactor.enabled = true;

            playerMovement.isMovementLocked = false;
        }

        // Restore the objective
        objectiveText.GetComponent<TMP_Text>().text =
            "Objective: Find a replacement fuse in the office";

        objectiveText.SetActive(true);

        // Monster starts on the first floor after retrying
        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance
                .RestoreCheckpointMonster();
        }
    }

    public void StartWakeUpDialogue()
    {
        wakingUp = true;
        StartDialogue(wakeUpDialogue);
    }

    public void StartMonsterDialogue()
    {
        StartDialogue(monsterDialogue, true, true);
    }

    public void StartEndingDialogue()
    {
        StartDialogue(endingDialogue, true, true);
    }

    public void StartPickupDialogue(string[] lines)
    {
        if (IsDialogueActive)
            return;

        StartCoroutine(PickupDialogue(lines));
    }

    private IEnumerator PickupDialogue(string[] lines)
    {
        playerMovement.isMovementLocked = true;

        ItemPickupAudio pickupAudio =
            playerMovement.GetComponentInChildren<ItemPickupAudio>();

        if (pickupAudio != null)
        {
            float duration = pickupAudio.PlayPickupSound();
            yield return new WaitForSeconds(duration);
        }

        StartDialogue(lines);
    }

    public void StartDialogue(
        string[] lines,
        bool freezePlayer = true,
        bool isMonster = false)
    {
        if (dialoguePanel.activeSelf ||
            lines == null ||
            lines.Length == 0)
        {
            return;
        }

        currentDialogue = lines;
        currentLine = 0;
        lockMovement = freezePlayer;

        monsterSpeaking = isMonster;

        dialogueText.color = monsterSpeaking
            ? monsterTextColor
            : originalTextColor;

        typingAudio.pitch = monsterSpeaking
            ? monsterPitch
            : originalPitch;

        if (lockMovement)
            playerMovement.isMovementLocked = true;

        dialoguePanel.SetActive(true);

        typingCoroutine = StartCoroutine(TypeDialogue());
    }

    void Update()
    {
        if (!dialoguePanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                StopCoroutine(typingCoroutine);

                dialogueText.text =
                    currentDialogue[currentLine];

                isTyping = false;
                typingAudio.Stop();

                return;
            }

            currentLine++;

            if (currentLine < currentDialogue.Length)
            {
                typingCoroutine =
                    StartCoroutine(TypeDialogue());
            }
            else
            {
                dialoguePanel.SetActive(false);

                if (PlayerManager.Instance != null &&
                    PlayerManager.Instance.endingStarted)
                {
                    monsterSpeaking = false;

                    typingAudio.Stop();
                    typingAudio.pitch = originalPitch;
                    dialogueText.color = originalTextColor;

                    playerMovement.isMovementLocked = true;

                    Debug.Log("Ending dialogue finished.");

                    StartCoroutine(FadeToBlack());

                    return;
                }

                if (!openingFinished)
                {
                    objectiveText.SetActive(true);
                    openingFinished = true;
                }

                if (wakingUp)
                {
                    objectiveText.GetComponent<TMP_Text>().text =
                        "Objective: Investigate the noise";

                    objectiveText.SetActive(true);

                    playerMovement.GetComponent<Interactor>()
                        .enabled = true;

                    wakingUp = false;
                }

                if (monsterSpeaking)
                {
                    objectiveText.GetComponent<TMP_Text>().text =
                        "Objective: Escape the house";

                    objectiveText.SetActive(true);

                    monsterSpeaking = false;

                    typingAudio.Stop();
                    typingAudio.pitch = originalPitch;
                    dialogueText.color = originalTextColor;

                    PlayerManager.Instance.mainGameStarted = true;

                    PlayerManager.Instance.GenerateSafePuzzle();

                    GameObject player =
                        GameObject.FindGameObjectWithTag("Player");

                    if (player != null)
                    {
                        HouseGameOver.monsterCheckpointPosition =
                            player.transform.position;
                    }

                    Debug.Log("Second checkpoint activated.");

                    if (HouseMonsterManager.Instance != null)
                    {
                        HouseMonsterManager.Instance.RespawnMonster();
                    }
                }

                if (lockMovement)
                    playerMovement.isMovementLocked = false;
            }
        }
    }

    IEnumerator TypeDialogue()
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in currentDialogue[currentLine])
        {
            dialogueText.text += letter;

            if (char.IsLetterOrDigit(letter))
            {
                typingAudio.PlayOneShot(typingSound);
            }

            yield return new WaitForSeconds(
                monsterSpeaking
                ? monsterTypingSpeed
                : typingSpeed
            );
        }

        isTyping = false;
    }
    public void StartTVDialogue(string[] lines)
    {
        if (IsDialogueActive)
            return;

        StartDialogue(lines);

        IsTVDialogue = IsDialogueActive;
    }

    public void InterruptTVDialogue()
    {
        if (!IsTVDialogue)
            return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        isTyping = false;
        IsTVDialogue = false;

        dialoguePanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.isMovementLocked = false;
    }
    public void SetObjective(string objective)
    {
        objectiveText.GetComponent<TMP_Text>().text =
            "Objective: " + objective;

        objectiveText.SetActive(true);
    }
    private IEnumerator FadeToBlack()
    {
        yield return new WaitForSeconds(endingDelay);

        objectiveText.SetActive(false);

        fadePanel.gameObject.SetActive(true);
        fadePanel.transform.SetAsLastSibling();
        fadePanel.alpha = 0f;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            fadePanel.alpha = Mathf.Clamp01(
                timer / fadeDuration
            );

            yield return null;
        }

        fadePanel.alpha = 1f;

        Debug.Log("Ending fade completed.");

        yield return new WaitForSeconds(2f);

        endingPanel.transform.SetAsLastSibling();
        endingPanel.SetActive(true);
    }
}