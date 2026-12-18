
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class InventorySlot
{
    public TileBase tile;
    public int count;
}

public class Inventory : MonoBehaviour
{
    public int slotCount = 8;
    public int selectedSlotIndex = 0;

    public InventorySlot[] slots;

    private void Awake()
    {
        slots = new InventorySlot[slotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public void AddItem(TileBase tile, int amount = 1)
    {
        if (tile == null) return;

        foreach (InventorySlot slot in slots)
        {
            if (slot.tile == tile && slot.count < 999)
            {
                slot.count += amount;
                return;
            }
        }

        foreach (InventorySlot slot in slots)
        {
            if (slot.tile == null)
            {
                slot.tile = tile;
                slot.count = amount;
                return;
            }
        }

        Debug.Log("Инвентарь заполнен!");
    }

    public bool RemoveItem(TileBase tile, int amount = 1)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.tile == tile && slot.count >= amount)
            {
                slot.count -= amount;

                if (slot.count <= 0)
                {
                    slot.tile = null;
                    slot.count = 0;
                }

                return true;
            }
        }

        return false;
    }

    public void SelectSlot(int index)
    {
        if (index >= 0 && index < slots.Length)
        {
            selectedSlotIndex = index;
        }
    }
}
