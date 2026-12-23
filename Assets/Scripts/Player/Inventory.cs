
using UnityEngine;
using UnityEngine.Tilemaps;

public enum ToolType
{
    None,
    Sword,
    Pickaxe,
    Axe
}

[System.Serializable]
public class InventorySlot
{
    public TileBase tile;
    public int count;

    public ToolType toolType;
    public Sprite icon;
}

public class Inventory : MonoBehaviour
{
    [Header("Настройки инвентаря")]
    public int slotCount = 8;
    public int selectedSlotIndex = 0;

    [Header("Текстуры инструментов")]
    public Sprite swordSprite;
    public Sprite pickaxeSprite;
    public Sprite axeSprite;

    public InventorySlot[] slots;

    private void Awake()
    {
        slots = new InventorySlot[slotCount];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    private void Start()
    {
        AddTool(ToolType.Sword, swordSprite);
        AddTool(ToolType.Pickaxe, pickaxeSprite);
        AddTool(ToolType.Axe, axeSprite);
    }

    public void AddTool(ToolType type, Sprite sprite)
    {
        if (type == ToolType.None || sprite == null)
            return;

        foreach (InventorySlot slot in slots)
        {
            if (slot.toolType == type)
                return;
        }

        foreach (InventorySlot slot in slots)
        {
            if (slot.tile == null && slot.toolType == ToolType.None)
            {
                slot.toolType = type;
                slot.icon = sprite;
                slot.count = 1;
                return;
            }
        }

        Debug.Log("Нет свободного места для инструмента!");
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
            if (slot.tile == null && slot.toolType == ToolType.None)
            {
                slot.tile = tile;
                slot.count = amount;
                slot.icon = null;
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
                    slot.icon = null;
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
