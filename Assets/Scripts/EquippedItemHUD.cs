using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquippedItemHUD : MonoBehaviour
{
    public InventoryUI inventory;
    public Image itemIcon;
    public TMP_Text itemName;
    public CanvasGroup canvasGroup;

    public GameObject candlePrefab;
    public float candlePlaceDistance = 0.75f;

    public LayerMask candleBlockingLayers;

    public float displayTime = 5f;
    public float fadeTime = 0.5f;

    private float timer;
    private int previousSlot = -1;
    private bool wasInventoryOpen;

    private HouseGameOver houseGameOver;

    void Start()
    {
        houseGameOver = GetComponentInParent<HouseGameOver>();

        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        if (SafeUI.IsOpen)
        {
            canvasGroup.alpha = 0f;
            return;
        }
        if (InventoryToggle.IsOpen ||
            HouseDialogueManager.IsDialogueActive ||
            (houseGameOver != null && houseGameOver.isGameOver))
        {
            wasInventoryOpen = InventoryToggle.IsOpen;
            canvasGroup.alpha = 0f;
            timer = 0f;
            return;
        }

        inventory.AutoEquip();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            inventory.CycleItem();
            ShowItem();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (inventory.equippedSlot == 2)
                UseBandage();

            else if (inventory.equippedSlot == 3)
                PlaceCandle();

            else if (inventory.equippedSlot == 4)
                UseLighter();
        }

        int slot = inventory.equippedSlot;

        if (slot == -1 || !inventory.HasItem(slot))
        {
            previousSlot = -1;
            wasInventoryOpen = false;
            canvasGroup.alpha = 0f;
            timer = 0f;
            return;
        }

        if (slot != previousSlot || wasInventoryOpen)
        {
            ShowItem();
        }

        previousSlot = slot;
        wasInventoryOpen = false;

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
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

    private void UseBandage()
    {
        if (PlayerManager.Instance == null ||
            PlayerManager.Instance.bandageAmount <= 0)
            return;

        PlayerHealth health =
            FindFirstObjectByType<PlayerHealth>();

        if (health == null ||
            health.currentHealth <= 0 ||
            health.currentHealth >= health.maxHealth)
            return;

        PlayerMovement player =
            health.GetComponent<PlayerMovement>();

        if (player != null &&
            (player.isMovementLocked || player.isHidden))
            return;

        health.Heal();

        PlayerManager.Instance.bandageAmount--;

        if (PlayerManager.Instance.bandageAmount == 0)
            inventory.CycleItem();

        Debug.Log("Bandage used.");
    }

    private void PlaceCandle()
    {
        if (PlayerManager.Instance == null ||
            PlayerManager.Instance.candleAmount <= 0 ||
            candlePrefab == null)
            return;

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player == null ||
            player.isMovementLocked ||
            player.isHidden)
            return;

        Vector3 position = player.transform.position +
            (Vector3)player.lastMoveDirection * candlePlaceDistance;

        if (Physics2D.OverlapCircle(
            position, 0.2f, candleBlockingLayers) != null)
            return;

        if (Physics2D.Linecast(
            player.transform.position,
            position, candleBlockingLayers).collider != null)
            return;

        PlayerManager.Instance.candleUses.Sort();

        int remainingUses =
            PlayerManager.Instance.candleUses[0];

        GameObject candle = Instantiate(
            candlePrefab, position, Quaternion.identity);

        candle.GetComponent<PlacedCandle>().remainingUses =
            remainingUses;

        PlayerManager.Instance.candleUses.RemoveAt(0);

        if (PlayerManager.Instance.candleAmount == 0)
            inventory.CycleItem();
    }

    private void UseLighter()
    {
        if (PlayerManager.Instance == null ||
            !PlayerManager.Instance.hasLighter)
            return;

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player == null ||
            player.isMovementLocked ||
            player.isHidden)
            return;

        PlacedCandle nearestCandle = null;
        float nearestDistance = 1.5f;

        foreach (PlacedCandle candle in
            FindObjectsByType<PlacedCandle>())
        {
            if (candle.isLit)
                continue;

            float distance = Vector2.Distance(
                player.transform.position,
                candle.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestCandle = candle;
            }
        }

        if (nearestCandle != null)
            nearestCandle.Ignite();
    }

    public void ShowItem()
    {
        int slot = inventory.equippedSlot;

        if (slot == -1 || !inventory.HasItem(slot))
            return;

        itemIcon.sprite = inventory.itemSlots[slot]
            .transform.Find("ItemIcon")
            .GetComponent<Image>().sprite;

        itemName.text = inventory.GetItemName(slot);

        canvasGroup.alpha = 1f;
        timer = displayTime;
    }
}