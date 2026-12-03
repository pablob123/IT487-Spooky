using UnityEngine;
using UnityEngine.Rendering.Universal; 

public class FlashlightController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light2D flashlight;
    [SerializeField] private GameObject playerLight;

    [Header("Controls")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F;
    [SerializeField] private float rotationSpeed = 720f;

    private bool isOn = false;
    private Vector2 facingDirection = Vector2.down;

    void Start()
    {
        if (flashlight == null)
            flashlight = GetComponentInChildren<Light2D>();

        if (flashlight != null)
            flashlight.enabled = isOn;
    }

    void Update()
    {
        HandleToggle();
        UpdateDirection();
        RotateFlashlight();
    }

    private void HandleToggle()
    {
        if (Input.GetKeyDown(toggleKey) && flashlight != null)
        {
            isOn = !isOn;
            flashlight.enabled = isOn;
        }
        if (playerLight != null)
        {
            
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
        float targetAngle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}