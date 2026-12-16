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

    private bool wakingUp = false;

    private string[] currentDialogue;
    private int currentLine = 0;
    private bool isTyping = false;
    private bool lockMovement;
    private bool openingFinished = false;
    private Coroutine typingCoroutine;

    private static HouseDialogueManager instance;

    public static bool IsDialogueActive =>
        instance != null &&
        instance.dialoguePanel != null &&
        instance.dialoguePanel.activeSelf;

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

    // NEW: Restore checkpoint after monster dialogue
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

        // Restore main game progression
        PlayerManager.Instance.mainGameStarted = true;

        PlayerManager.Instance.hasAtticKey = false;
        PlayerManager.Instance.atticUnlocked = false;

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
            // Restore saved checkpoint position
            player.transform.position =
                HouseGameOver.monsterCheckpointPosition;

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

                // Monster finished speaking
                if (monsterSpeaking)
                {
                    objectiveText.GetComponent<TMP_Text>().text =
                        "Objective: Escape the house";

                    objectiveText.SetActive(true);

                    monsterSpeaking = false;

                    // Restore original dialogue settings
                    typingAudio.Stop();
                    typingAudio.pitch = originalPitch;
                    dialogueText.color = originalTextColor;

                    PlayerManager.Instance.mainGameStarted = true;

                    GameObject player =
                        GameObject.FindGameObjectWithTag("Player");

                    if (player != null)
                    {
                        HouseGameOver.monsterCheckpointPosition =
                            player.transform.position;
                    }

                    Debug.Log("Second checkpoint activated.");

                    // Respawn monster in basement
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
}