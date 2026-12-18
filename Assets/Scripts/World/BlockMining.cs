
using UnityEngine;
using UnityEngine.Tilemaps;

public class BlockMining : MonoBehaviour
{
    public Tilemap groundTilemap;
    public Camera mainCamera;
    public float miningDistance = 4f;

    private Inventory inventory;

    private void Start()
    {
        inventory = GetComponent<Inventory>();

        if (inventory == null)
            Debug.LogError("На Player отсутствует Inventory!");
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MineBlock();
        }
    }

    private void MineBlock()
    {
        if (groundTilemap == null || mainCamera == null)
            return;

        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = -mainCamera.transform.position.z;

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector3Int cell =
            groundTilemap.WorldToCell(worldPosition);

        TileBase tile = groundTilemap.GetTile(cell);

        if (tile == null)
            return;

        Vector3 blockPosition =
            groundTilemap.GetCellCenterWorld(cell);

        if (Vector2.Distance(transform.position, blockPosition)
            > miningDistance)
            return;

        // Удаляем блок из мира
        groundTilemap.SetTile(cell, null);

        // Добавляем его в инвентарь
        inventory.AddItem(tile);
    }
}
