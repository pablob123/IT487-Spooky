using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public GameObject inventoryPanel;

    public static bool IsOpen { get; private set; }

    private HouseGameOver houseGameOver;

    void Start()
    {
        houseGameOver = GetComponent<HouseGameOver>();

        CloseInventory();
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        if (SafeUI.IsOpen)
            return;
        if (houseGameOver != null && houseGameOver.isGameOver)
        {
            CloseInventory();
            return;
        }

        HouseMonsterAI monster = FindAnyObjectByType<HouseMonsterAI>();

        if (monster != null && monster.isChasing)
        {
            CloseInventory();
            return;
        }

        if (HouseDialogueManager.IsDialogueActive)
        {
            CloseInventory();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            IsOpen = !IsOpen;
            inventoryPanel.SetActive(IsOpen);
        }
    }

    public void CloseInventory()
    {
        IsOpen = false;
        inventoryPanel.SetActive(false);
    }

    void OnDestroy()
    {
        IsOpen = false;
    }
}