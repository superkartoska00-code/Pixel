
using UnityEngine;
using UnityEngine.Tilemaps;

public class BlockMining : MonoBehaviour
{
    [Header("Настройки добычи")]
    public Tilemap groundTilemap;
    public Camera mainCamera;
    public float miningDistance = 4f;
    public float miningTime = 1.2f;

    private Inventory inventory;

    private Vector3Int currentCell;
    private TileBase currentTile;
    private float miningProgress;
    private bool isMining;

    private void Start()
    {
        inventory = GetComponent<Inventory>();

        if (inventory == null)
            Debug.LogError("На Player отсутствует Inventory!");
    }

    private void Update()
    {
        if (!Input.GetMouseButton(0))
        {
            ResetMining();
            return;
        }

        if (inventory == null || groundTilemap == null || mainCamera == null)
            return;

        // Проверяем выбранный инструмент
        int selectedIndex = inventory.selectedSlotIndex;

        if (selectedIndex < 0 || selectedIndex >= inventory.slots.Length)
            return;

        InventorySlot selectedSlot = inventory.slots[selectedIndex];

        // Только кирка может добывать блоки
        if (selectedSlot.toolType != ToolType.Pickaxe)
        {
            ResetMining();
            return;
        }

        // Получаем позицию курсора в игровом мире
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = -mainCamera.transform.position.z;

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector3Int cell =
            groundTilemap.WorldToCell(worldPosition);

        TileBase tile = groundTilemap.GetTile(cell);

        if (tile == null)
        {
            ResetMining();
            return;
        }

        // Проверяем расстояние до блока
        Vector3 blockPosition =
            groundTilemap.GetCellCenterWorld(cell);

        if (Vector2.Distance(transform.position, blockPosition)
            > miningDistance)
        {
            ResetMining();
            return;
        }

        // Если начали добывать другой блок — сбрасываем прогресс
        if (!isMining || currentCell != cell || currentTile != tile)
        {
            currentCell = cell;
            currentTile = tile;
            miningProgress = 0f;
            isMining = true;
        }

        // Увеличиваем прогресс добычи
        miningProgress += Time.deltaTime;

        // Завершаем добычу
        if (miningProgress >= miningTime)
        {
            groundTilemap.SetTile(cell, null);
            inventory.AddItem(tile);

            ResetMining();
        }
    }

    private void ResetMining()
    {
        isMining = false;
        miningProgress = 0f;
        currentTile = null;
    }
}
