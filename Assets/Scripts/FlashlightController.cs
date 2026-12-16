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
    public bool hasFlashlight = false;
    private Vector2 facingDirection = Vector2.down;

    private PlayerMovement player;
    private bool wasHidden = false;

    void Start()
    {
        if (inventoryManager == null)
            inventoryManager = FindAnyObjectByType<InventoryManager>();

        if (flashlight != null)
            flashlight.enabled = isOn;

        player = GetComponentInParent<PlayerMovement>();
    }

    void Update()
    {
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
                playerLight.SetActive(!isOn && KitchenTrigger.powerOut);

            wasHidden = false;
        }

        HandleToggle();
        UpdateDirection();
        RotateFlashlight();
    }

    private void HandleToggle()
    {
        if (!hasFlashlight) return;

        if (Input.GetKeyDown(toggleKey) && flashlight != null)
        {
            isOn = !isOn;
            flashlight.enabled = isOn;

            if (playerLight != null)
                playerLight.SetActive(!isOn && KitchenTrigger.powerOut);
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