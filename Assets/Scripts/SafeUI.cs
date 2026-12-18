using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SafeUI : MonoBehaviour
{
    public TMP_Text[] digitTexts;
    public Outline[] digitOutlines;
    public TMP_Text attemptsText;

    public static bool IsOpen { get; private set; }

    private int[] digits = new int[4];
    private int selectedDigit;
    private int openedFrame;

    private SafeInteraction currentSafe;
    private PlayerMovement playerMovement;

    public void OpenSafe(SafeInteraction safe)
    {
        if (IsOpen)
            return;

        currentSafe = safe;

        playerMovement =
            FindFirstObjectByType<PlayerMovement>();

        if (playerMovement == null)
            return;

        PlayerManager.Instance.GenerateSafePuzzle();

        digits = new int[4];
        selectedDigit = 0;

        playerMovement.isMovementLocked = true;

        IsOpen = true;
        openedFrame = Time.frameCount;

        gameObject.SetActive(true);

        UpdateUI();
    }

    void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame)
            return;

        if (Input.GetKeyDown(KeyCode.A))
            selectedDigit = (selectedDigit + 3) % 4;

        if (Input.GetKeyDown(KeyCode.D))
            selectedDigit = (selectedDigit + 1) % 4;

        if (Input.GetKeyDown(KeyCode.W))
            digits[selectedDigit] =
                (digits[selectedDigit] + 1) % 10;

        if (Input.GetKeyDown(KeyCode.S))
            digits[selectedDigit] =
                (digits[selectedDigit] + 9) % 10;

        if (Input.GetKeyDown(KeyCode.E))
            CheckCombination();

        if (Input.GetKeyDown(KeyCode.Escape))
            CloseSafe();

        if (IsOpen)
            UpdateUI();
    }

    void CheckCombination()
    {
        string enteredCode = "";

        foreach (int digit in digits)
            enteredCode += digit.ToString();

        if (enteredCode == PlayerManager.safeCode)
        {
            PlayerManager.safeUnlocked = true;

            currentSafe.UpdateSprite();

            CloseSafe();

            HouseDialogueManager objectiveManager =
                FindFirstObjectByType<HouseDialogueManager>();

            if (objectiveManager != null)
                objectiveManager.SetObjective("Pick up the crowbar");

            Debug.Log("Safe unlocked!");

            return;
        }

        PlayerManager.safeAttempts++;

        attemptsText.color = new Color(
            0.85f, 0.3f, 0.3f
        );

        if (PlayerManager.safeAttempts >= 3)
        {
            PlayerManager.Instance.RegenerateSafePuzzle();

            CloseSafe();

            HouseDialogueManager dialogue =
                FindFirstObjectByType<HouseDialogueManager>();

            if (dialogue != null)
            {
                dialogue.StartDialogue(new string[]
                {
                    "The combination has changed.",
                    "I should check the TV again."
                });
            }

            Debug.Log("Safe combination changed!");
        }
    }

    void UpdateUI()
    {
        for (int i = 0; i < digits.Length; i++)
        {
            digitTexts[i].text = digits[i].ToString();

            digitOutlines[i].enabled =
                i == selectedDigit;
        }

        attemptsText.text = "Attempts Remaining: " +
            (3 - PlayerManager.safeAttempts);

        if (PlayerManager.safeAttempts == 0)
        {
            attemptsText.color = new Color(
                0.66f, 0.77f, 0.61f
            );
        }
    }

    public void CloseSafe()
    {
        IsOpen = false;

        if (playerMovement != null)
            playerMovement.isMovementLocked = false;

        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        IsOpen = false;
    }
}