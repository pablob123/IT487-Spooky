using UnityEngine;
using TMPro;

public class HealthMonitorUI : MonoBehaviour
{
    public TMP_Text healthStatus;
    public HeartbeatUI heartbeat;

    public CanvasGroup canvasGroup;
    public float displayTime = 3f;
    public float fadeTime = 0.5f;

    public bool alwaysVisible = false;

    private float displayTimer;
    private int previousHealth;
    private PlayerHealth playerHealth;

    void Start()
    {
        canvasGroup.alpha = alwaysVisible ? 1f : 0f;
    }

    void Update()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();

            if (playerHealth == null)
                return;

            previousHealth = playerHealth.currentHealth;
        }

        if (playerHealth.currentHealth != previousHealth)
        {
            previousHealth = playerHealth.currentHealth;
            displayTimer = displayTime;
            canvasGroup.alpha = 1f;
        }

        switch (playerHealth.currentHealth)
        {
            case 3:
                SetStatus("FINE", "#70C98A", 1f);
                break;

            case 2:
                SetStatus("CAUTION", "#D6B64C", 1.5f);
                break;

            case 1:
                SetStatus("DANGER", "#E14C4C", 2.5f);
                break;

            case 0:
                SetStatus("DEAD", "#E14C4C", 0f);
                break;
        }

        if (alwaysVisible)
        {
            canvasGroup.alpha = 1f;
            return;
        }

        if (displayTimer > 0f)
        {
            displayTimer -= Time.deltaTime;
        }
        else
        {
            canvasGroup.alpha = Mathf.MoveTowards(
                canvasGroup.alpha,
                0f,
                Time.deltaTime / fadeTime
            );
        }
    }

    void SetStatus(string status, string hexColor, float speed)
    {
        ColorUtility.TryParseHtmlString(hexColor, out Color color);

        healthStatus.text = status;
        healthStatus.color = color;

        heartbeat.color = color;
        heartbeat.beatSpeed = speed;
    }
}