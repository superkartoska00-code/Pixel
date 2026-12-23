
using UnityEngine;
using UnityEngine.Tilemaps;

public class BlockPlacement : MonoBehaviour
{
    [Header("Настройки")]
    public Tilemap groundTilemap;
    public Camera mainCamera;
    public float placementDistance = 4f;

    private Inventory inventory;
    private Collider2D playerCollider;

    private void Start()
    {
        inventory = GetComponent<Inventory>();
        playerCollider = GetComponent<Collider2D>();

        if (inventory == null)
            Debug.LogError("Не найден Inventory на Player!");
    }

    private void Update()
    {
        if (inventory == null) return;

        // Выбор ячейки клавишами 1-8
        for (int i = 0; i < 8; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                inventory.SelectSlot(i);
            }
        }

        // Установка правой кнопкой мыши
        if (Input.GetMouseButtonDown(1))
        {
            PlaceBlock();
        }
    }

    private void PlaceBlock()
    {
        if (groundTilemap == null || mainCamera == null)
            return;

        InventorySlot slot =
            inventory.slots[inventory.selectedSlotIndex];

        if (slot.tile == null || slot.count <= 0)
            return;

        Vector3 mousePosition = Input.mousePosition;

        mousePosition.z =
            -mainCamera.transform.position.z;

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector3Int cell =
            groundTilemap.WorldToCell(worldPosition);

        // Нельзя поставить блок туда, где уже есть блок
        if (groundTilemap.HasTile(cell))
            return;

        Vector3 blockPosition =
            groundTilemap.GetCellCenterWorld(cell);

        // Проверяем расстояние
        if (Vector2.Distance(transform.position, blockPosition)
            > placementDistance)
            return;

        // Нельзя поставить блок внутрь персонажа
        Vector3 cellSize = groundTilemap.cellSize;
        Bounds blockBounds = new Bounds(
            blockPosition,
            new Vector3(cellSize.x, cellSize.y, 0.1f)
        );

        if (playerCollider != null &&
            playerCollider.bounds.Intersects(blockBounds))
            return;

        // Ставим блок
        groundTilemap.SetTile(cell, slot.tile);

        // Убираем один блок из инвентаря
        inventory.RemoveItem(slot.tile);
    }
}
