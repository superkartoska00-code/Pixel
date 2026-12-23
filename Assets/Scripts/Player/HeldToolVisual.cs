
using UnityEngine;

public class HeldToolVisual : MonoBehaviour
{
    public Inventory inventory;
    public SpriteRenderer toolRenderer;

    private void Update()
    {
        if (inventory == null || toolRenderer == null)
            return;

        int index = inventory.selectedSlotIndex;

        if (index < 0 || index >= inventory.slots.Length)
        {
            toolRenderer.enabled = false;
            return;
        }

        InventorySlot slot = inventory.slots[index];

        if (slot.toolType == ToolType.None || slot.icon == null)
        {
            toolRenderer.enabled = false;
            return;
        }

        toolRenderer.sprite = slot.icon;
        toolRenderer.enabled = true;
    }
}
