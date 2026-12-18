using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WallClue : MonoBehaviour
{
    public LayerMask wallLayer;
    public Transform revealPoint;

    private SpriteRenderer[] sprites;
    private Light2D flashlight;

    void Start()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();

        FlashlightController controller =
            FindAnyObjectByType<FlashlightController>();

        if (controller != null)
            flashlight = controller.Flashlight;

        SetVisible(false);
    }

    void LateUpdate()
    {
        if (flashlight == null)
        {
            FlashlightController controller =
                FindAnyObjectByType<FlashlightController>();

            if (controller != null)
                flashlight = controller.Flashlight;
        }

        SetVisible(IsIlluminated());
    }

    private bool IsIlluminated()
    {
        // Only reveal clues after the monster dialogue
        if (PlayerManager.Instance == null ||
            !PlayerManager.Instance.mainGameStarted)
            return false;

        if (flashlight == null || !flashlight.isActiveAndEnabled)
            return false;

        if (revealPoint == null)
            return false;

        Vector2 target = revealPoint.position;

        Vector2 origin = flashlight.transform.position;
        Vector2 direction = target - origin;

        if (direction.magnitude > flashlight.pointLightOuterRadius)
            return false;

        if (Vector2.Angle(flashlight.transform.up, direction) >
            flashlight.pointLightOuterAngle / 2f)
            return false;

        if (Physics2D.Linecast(
    origin, target, wallLayer).collider != null)
            return false;

        return true;
    }

    private void SetVisible(bool visible)
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.enabled = visible;
        }
    }
}