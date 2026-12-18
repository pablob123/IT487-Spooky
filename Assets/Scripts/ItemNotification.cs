using UnityEngine;
using TMPro;
using System.Collections;

public class ItemNotification : MonoBehaviour
{
    public static ItemNotification Instance;

    public float displayTime = 5f;
    public float fadeTime = 0.5f;

    private TMP_Text notificationText;
    private CanvasGroup canvasGroup;
    private Coroutine notificationCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
            return;

        Instance = this;

        notificationText = GetComponent<TMP_Text>();
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ShowItem(string itemName)
    {
        Debug.Log("Item notification triggered: " + itemName);

        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);

        notificationCoroutine = StartCoroutine(
            DisplayNotification(itemName));
    }

    private IEnumerator DisplayNotification(string itemName)
    {
        notificationText.text = itemName + " Acquired";
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(displayTime);

        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.deltaTime / fadeTime;
            yield return null;
        }

        canvasGroup.alpha = 0f;
        notificationCoroutine = null;
    }
}