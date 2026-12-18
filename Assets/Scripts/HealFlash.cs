using UnityEngine;
using System.Collections;

public class HealFlash : MonoBehaviour
{
    public float fadeTime = 0.5f;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashEffect());
    }

    private IEnumerator FlashEffect()
    {
        canvasGroup.alpha = 1f;

        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha = Mathf.MoveTowards(
                canvasGroup.alpha,
                0f,
                Time.deltaTime / fadeTime
            );

            yield return null;
        }
    }
}