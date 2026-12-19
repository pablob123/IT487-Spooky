using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashlightController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light2D flashlight;
    [SerializeField] private GameObject playerLight;
    [SerializeField] private InventoryManager inventoryManager;

    [Header("Controls")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F;
    [SerializeField] private float rotationSpeed = 720f;

    private bool isOn = false;
    public Light2D Flashlight => flashlight;
    public bool hasFlashlight = false;
    private Vector2 facingDirection = Vector2.down;

    private PlayerMovement player;
    private bool wasHidden = false;

    private bool testingMode = false;

    private InventoryUI inventory;

    void Start()
    {
        if (inventoryManager == null)
            inventoryManager = FindAnyObjectByType<InventoryManager>();

        inventory = FindFirstObjectByType<InventoryUI>(
            FindObjectsInactive.Include);

        if (flashlight != null)
            flashlight.enabled = isOn;

        player = GetComponentInParent<PlayerMovement>();
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        if (InventoryToggle.IsOpen || SafeUI.IsOpen)
            return;

#if UNITY_EDITOR
        HandleTestingMode();
#endif

        if (player != null && player.isHidden)
        {
            if (flashlight != null)
                flashlight.enabled = false;

            if (playerLight != null)
                playerLight.SetActive(false);

            wasHidden = true;
            return;
        }

        if (wasHidden)
        {
            if (flashlight != null)
                flashlight.enabled = isOn;

            if (playerLight != null)
                playerLight.SetActive(!isOn &&
                    (KitchenTrigger.powerOut || testingMode));

            wasHidden = false;
        }

        HandleToggle();
        UpdateDirection();
        RotateFlashlight();
    }

    private void HandleTestingMode()
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            testingMode = !testingMode;

            if (!hasFlashlight && !testingMode)
            {
                isOn = false;

                if (flashlight != null)
                    flashlight.enabled = false;
            }

            Debug.Log("Flashlight testing mode: " + testingMode);
        }

        if (testingMode || Input.GetKeyDown(KeyCode.F8))
        {
            GameObject houseLight = GameObject.Find("HouseLight");

            if (houseLight != null)
            {
                Light2D light = houseLight.GetComponent<Light2D>();

                if (light != null)
                {
                    light.intensity =
                        testingMode || KitchenTrigger.powerOut
                        ? 0.05f : 1f;
                }
            }

            if (playerLight != null)
                playerLight.SetActive(!isOn &&
                    (testingMode || KitchenTrigger.powerOut));
        }
    }

    private void HandleToggle()
    {
        if (!hasFlashlight && !testingMode)
            return;

        if (HouseDialogueManager.IsDialogueActive ||
            (player != null && player.isMovementLocked))
            return;

        if (!testingMode &&
            (inventory == null || inventory.equippedSlot != 1))
        {
            isOn = false;

            if (flashlight != null)
                flashlight.enabled = false;

            if (playerLight != null)
                playerLight.SetActive(KitchenTrigger.powerOut);

            return;
        }

        if (Input.GetKeyDown(toggleKey) && flashlight != null)
        {
            isOn = !isOn;
            flashlight.enabled = isOn;

            if (playerLight != null)
                playerLight.SetActive(!isOn &&
                    (KitchenTrigger.powerOut || testingMode));
        }
    }

    private void UpdateDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 moveInput = new Vector2(x, y);

        if (moveInput.sqrMagnitude > 0.01f)
            facingDirection = moveInput.normalized;
    }

    private void RotateFlashlight()
    {
        float targetAngle = Mathf.Atan2(
            facingDirection.y,
            facingDirection.x
        ) * Mathf.Rad2Deg - 90f;

        Quaternion targetRotation =
            Quaternion.Euler(0f, 0f, targetAngle);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}