using UnityEngine;
using UnityEngine.Rendering.Universal;

public class KeyGlimmer : MonoBehaviour
{
    public float glimmerInterval = 3f;
    public float glimmerDuration = 0.2f;

    private Light2D glimmer;
    private float timer;

    void Start()
    {
        glimmer = GetComponent<Light2D>();
        glimmer.enabled = false;
    }

    void Update()
    {
        if (PlayerManager.Instance == null ||
            !PlayerManager.Instance.mainGameStarted ||
            PlayerManager.Instance.hasAtticKey ||
            PlayerManager.Instance.atticUnlocked ||
            HouseDialogueManager.IsDialogueActive)
        {
            glimmer.enabled = false;
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;

        // Briefly flash the light.
        glimmer.enabled = timer >= glimmerInterval;

        if (timer >= glimmerInterval + glimmerDuration)
        {
            timer = 0f;
            glimmer.enabled = false;
        }
    }
}