using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Image[] itemSlots;

    public Color normalColor = new Color32(40, 48, 36, 255);
    public Color selectedColor = new Color32(210, 185, 120, 255);

    public Image selectedItemIcon;
    public TMP_Text selectedItemName;
    public TMP_Text selectedItemDetail;

    public TMP_Text gameplayObjective;
    public TMP_Text inventoryObjective;

    private int selectedSlot = 0;
    public int equippedSlot = -1;

    private string[] itemNames =
    {
        "Attic Key",
        "Flashlight",
        "Bandage",
        "Candle",
        "Lighter",
        "Crowbar"
    };

    private string[] itemDescriptions =
    {
        "An old key stolen from the monster. It should unlock the attic.",

        "I have to be careful with the monster seeing the light. It should reveal anything hidden.",

        "Can be used to treat injuries.",

        "Its flame might distract the monster.",

        "Can be used to light a candle.",

        "Could be used to remove wooden boards."
    };

    void OnEnable()
    {
        UpdateSelection();
        UpdateObjective();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D) && selectedSlot % 3 < 2)
            selectedSlot++;

        if (Input.GetKeyDown(KeyCode.A) && selectedSlot % 3 > 0)
            selectedSlot--;

        if (Input.GetKeyDown(KeyCode.W) && selectedSlot >= 3)
            selectedSlot -= 3;

        if (Input.GetKeyDown(KeyCode.S) && selectedSlot < 3)
            selectedSlot += 3;

        if (Input.GetKeyDown(KeyCode.E) && HasItem(selectedSlot) && selectedSlot != 0)
        {
            if (equippedSlot == selectedSlot)
                equippedSlot = -1;
            else
                equippedSlot = selectedSlot;
        }

        UpdateSelection();
        UpdateObjective();
    }

    public bool HasItem(int slot)
    {
        if (PlayerManager.Instance == null)
            return false;

        switch (slot)
        {
            case 0:
                return PlayerManager.Instance.hasAtticKey;

            case 1:
                FlashlightController flashlight =
                    FindFirstObjectByType<FlashlightController>();

                return flashlight != null && flashlight.hasFlashlight;

            case 2:
                return PlayerManager.Instance.bandageAmount > 0;

            case 3:
                return PlayerManager.Instance.candleAmount > 0;

            case 4:
                return PlayerManager.Instance.hasLighter;

            case 5:
                return PlayerManager.Instance.hasCrowbar;

            default:
                return false;
        }
    }

    public string GetItemName(int slot)
    {
        return itemNames[slot];
    }

    public void CycleItem()
    {
        for (int i = 1; i <= itemSlots.Length; i++)
        {
            int slot = (equippedSlot + i) % itemSlots.Length;

            if (HasItem(slot) && slot != 0)
            {
                equippedSlot = slot;
                return;
            }
        }

        equippedSlot = -1;
    }

    public void AutoEquip()
    {
        if (equippedSlot == -1 || equippedSlot == 0 || !HasItem(equippedSlot))
        {
            equippedSlot = -1;
            CycleItem();
        }
    }

    void UpdateObjective()
    {
        if (gameplayObjective != null && inventoryObjective != null)
        {
            inventoryObjective.text = gameplayObjective.gameObject.activeSelf
                ? gameplayObjective.text.Replace("Objective: ", "")
                : "";
        }
    }

    void UpdateSelection()
    {
        if (equippedSlot != -1 && !HasItem(equippedSlot))
            equippedSlot = -1;

        for (int i = 0; i < itemSlots.Length; i++)
        {
            itemSlots[i].color = normalColor;

            Outline outline = itemSlots[i].GetComponent<Outline>();
            outline.effectColor = selectedColor;
            outline.enabled = i == selectedSlot;

            itemSlots[i].transform.Find("ItemIcon")
                .gameObject.SetActive(HasItem(i));
        }

        TMP_Text bandageText = itemSlots[2].transform
            .Find("ItemAmount").GetComponent<TMP_Text>();

        TMP_Text candleText = itemSlots[3].transform
            .Find("ItemAmount").GetComponent<TMP_Text>();

        bandageText.text = HasItem(2)
            ? "x" + PlayerManager.Instance.bandageAmount
            : "";

        candleText.text = HasItem(3)
            ? "x" + PlayerManager.Instance.candleAmount
            : "";

        if (!HasItem(selectedSlot))
        {
            selectedItemIcon.enabled = false;
            selectedItemName.text = "";
            selectedItemDetail.text = "";
            return;
        }

        selectedItemIcon.enabled = true;

        selectedItemIcon.sprite = itemSlots[selectedSlot]
            .transform.Find("ItemIcon").GetComponent<Image>().sprite;

        selectedItemName.text = itemNames[selectedSlot];
        selectedItemDetail.text = itemDescriptions[selectedSlot];

        if (selectedSlot == equippedSlot)
            selectedItemName.text +=
                "\n<size=70%><color=#70C98A>[Equipped]</color></size>";
    }
}