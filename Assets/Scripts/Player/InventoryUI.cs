
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;

    private Image[] itemIcons;
    private TMP_Text[] countTexts;

    private void Start()
    {
        int slotCount = transform.childCount;

        itemIcons = new Image[slotCount];
        countTexts = new TMP_Text[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            Transform slot = transform.GetChild(i);

            Transform icon = slot.Find("ItemIcon");
            Transform count = slot.Find("CountText");

            if (icon != null)
                itemIcons[i] = icon.GetComponent<Image>();

            if (count != null)
                countTexts[i] = count.GetComponent<TMP_Text>();
        }

        UpdateInventoryUI();
    }

    private void Update()
    {
        UpdateInventoryUI();
    }

    private void UpdateInventoryUI()
    {
        if (inventory == null || inventory.slots == null)
            return;

        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (i >= inventory.slots.Length)
                break;

            InventorySlot slot = inventory.slots[i];

            if (slot.tile != null)
            {
                Tile tile = slot.tile as Tile;

                if (tile != null && itemIcons[i] != null)
                {
                    itemIcons[i].sprite = tile.sprite;
                    itemIcons[i].enabled = true;
                }

                if (countTexts[i] != null)
                {
                    countTexts[i].text = slot.count.ToString();
                    countTexts[i].enabled = true;
                }
            }
            else
            {
                if (itemIcons[i] != null)
                    itemIcons[i].enabled = false;

                if (countTexts[i] != null)
                    countTexts[i].enabled = false;
            }
        }
    }
}
