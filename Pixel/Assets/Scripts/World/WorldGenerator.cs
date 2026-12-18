
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class WorldGenerator : MonoBehaviour
{
    [Header("Размер мира")]
    public int worldWidth = 150;
    public int baseHeight = 30;
    public int heightVariation = 8;

    [Header("Генерация рельефа")]
    public float terrainScale = 0.04f;
    public int seed = 12345;

    [Header("Естественные пещеры")]
    public bool generateCaves = true;
    public float caveScale = 0.09f;

    [Range(0f, 1f)]
    public float caveThreshold = 0.68f;

    [Header("Заброшенные шахты")]
    public bool generateMines = true;
    public int mineCount = 3;
    public int shaftDepth = 15;
    public int shaftWidth = 3;
    public int tunnelLength = 14;

    [Header("Tilemap")]
    public Tilemap groundTilemap;

    [Header("Текстуры блоков")]
    public Sprite grassSprite;
    public Sprite dirtSprite;
    public Sprite stoneSprite;

    [Header("Текстуры руд")]
    public Sprite copperSprite;
    public Sprite ironSprite;
    public Sprite silverSprite;
    public Sprite platinumSprite;

    [Header("Генерация руд")]
    public bool generateOres = true;

    public int copperVeins = 25;
    public int ironVeins = 20;
    public int silverVeins = 14;
    public int platinumVeins = 8;

    private Tile grassTile;
    private Tile dirtTile;
    private Tile stoneTile;

    private Tile copperTile;
    private Tile ironTile;
    private Tile silverTile;
    private Tile platinumTile;

    private int[] surfaceHeights;

    private void Start()
    {
        if (!CheckSettings())
            return;

        CreateTiles();
        GenerateWorld();
    }

    private bool CheckSettings()
    {
        if (groundTilemap == null ||
            grassSprite == null ||
            dirtSprite == null ||
            stoneSprite == null)
        {
            Debug.LogError(
                "Проверь Tilemap и текстуры блоков!"
            );

            return false;
        }

        return true;
    }

    private void CreateTiles()
    {
        grassTile = CreateTile(grassSprite);
        dirtTile = CreateTile(dirtSprite);
        stoneTile = CreateTile(stoneSprite);

        if (copperSprite != null)
            copperTile = CreateTile(copperSprite);

        if (ironSprite != null)
            ironTile = CreateTile(ironSprite);

        if (silverSprite != null)
            silverTile = CreateTile(silverSprite);

        if (platinumSprite != null)
            platinumTile = CreateTile(platinumSprite);
    }

    private Tile CreateTile(Sprite sprite)
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        return tile;
    }

    public void GenerateWorld()
    {
        groundTilemap.ClearAllTiles();

        surfaceHeights = new int[worldWidth];

        // Создаём поверхность и подземный массив
        for (int x = 0; x < worldWidth; x++)
        {
            float noise = Mathf.PerlinNoise(
                (x + seed) * terrainScale,
                seed * 0.001f
            );

            int surfaceHeight = baseHeight +
                Mathf.RoundToInt(noise * heightVariation);

            surfaceHeights[x] = surfaceHeight;

            for (int y = 0; y < surfaceHeight; y++)
            {
                if (generateCaves &&
                    y > 2 &&
                    y < surfaceHeight - 5)
                {
                    float caveNoise = Mathf.PerlinNoise(
                        (x + seed) * caveScale,
                        (y + seed) * caveScale
                    );

                    if (caveNoise > caveThreshold)
                        continue;
                }

                Tile tile;

                if (y == surfaceHeight - 1)
                    tile = grassTile;
                else if (y >= surfaceHeight - 5)
                    tile = dirtTile;
                else
                    tile = stoneTile;

                groundTilemap.SetTile(
                    new Vector3Int(x, y, 0),
                    tile
                );
            }
        }

        // Создаём заброшенные шахты
        if (generateMines)
            GenerateMines();

        // Генерируем скопления руд
        if (generateOres)
            GenerateOres();

        Debug.Log("Мир с шахтами и рудными жилами создан!");
    }

    // ==============================
    // ЗАБРОШЕННЫЕ ШАХТЫ
    // ==============================

    private void GenerateMines()
    {
        if (worldWidth < 30 || mineCount <= 0)
            return;

        System.Random random = new System.Random(seed);

        List<int> minePositions = new List<int>();

        int minDistance = Mathf.Max(
            15,
            worldWidth / (mineCount + 1)
        );

        int attempts = 0;

        while (minePositions.Count < mineCount &&
               attempts < mineCount * 20)
        {
            attempts++;

            int x = random.Next(8, worldWidth - 8);

            bool tooClose = false;

            foreach (int existingX in minePositions)
            {
                if (Mathf.Abs(x - existingX) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
                minePositions.Add(x);
        }

        foreach (int x in minePositions)
        {
            CreateMine(x, random);
        }
    }

    private void CreateMine(int centerX, System.Random random)
    {
        int surfaceY = surfaceHeights[centerX];

        int depth = Mathf.Min(
            shaftDepth,
            surfaceY - 5
        );

        int bottomY = surfaceY - depth;

        // Вертикальная шахта
        CarveTunnel(
            centerX,
            surfaceY - 1,
            shaftWidth,
            depth
        );

        int direction = random.Next(0, 2) == 0 ? -1 : 1;

        int length = random.Next(
            tunnelLength - 4,
            tunnelLength + 5
        );

        // Главный тоннель
        CarveTunnel(
            centerX + direction * (length / 2),
            bottomY,
            length,
            2,
            direction
        );

        // Ответвление
        CarveTunnel(
            centerX - direction * (length / 3),
            bottomY - 4,
            length / 2,
            2,
            -direction
        );

        // Дополнительный проход
        int branchX = centerX + direction * (length / 3);

        CarveTunnel(
            branchX,
            bottomY - 4,
            2,
            5
        );
    }

    private void CarveTunnel(
        int startX,
        int startY,
        int length,
        int height,
        int direction = 0)
    {
        for (int i = 0; i < length; i++)
        {
            int x = direction == 0
                ? startX - length / 2 + i
                : startX + i * direction;

            for (int y = 0; y < height; y++)
            {
                int tileY = startY - y;

                if (x < 0 || x >= worldWidth || tileY < 0)
                    continue;

                groundTilemap.SetTile(
                    new Vector3Int(x, tileY, 0),
                    null
                );
            }
        }
    }

    // ==============================
    // ГЕНЕРАЦИЯ РУД
    // ==============================

    private void GenerateOres()
    {
        System.Random random = new System.Random(seed + 100);

        GenerateOreVeins(
            copperTile, copperVeins,
            5, 17, 4, 7, random
        );

        GenerateOreVeins(
            ironTile, ironVeins,
            10, 25, 3, 6, random
        );

        GenerateOreVeins(
            silverTile, silverVeins,
            17, 32, 2, 5, random
        );

        GenerateOreVeins(
            platinumTile, platinumVeins,
            25, 100, 1, 4, random
        );
    }


    private void GenerateOreVeins(
        Tile oreTile,
        int veinCount,
        int minDepth,
        int maxDepth,
        int minSize,
        int maxSize,
        System.Random random)
    {
        if (oreTile == null || veinCount <= 0 || worldWidth < 5)
            return;

        for (int vein = 0; vein < veinCount; vein++)
        {
            int startX = random.Next(2, worldWidth - 2);

            int maxPossibleDepth = surfaceHeights[startX] - 2;
            int depthLimit = Mathf.Min(maxDepth, maxPossibleDepth);

            if (depthLimit < minDepth)
                continue;

            int depth = random.Next(minDepth, depthLimit + 1);
            int startY = surfaceHeights[startX] - depth;

            int targetSize = random.Next(minSize, maxSize + 1);

            List<Vector3Int> frontier = new List<Vector3Int>();
            HashSet<Vector3Int> visited = new HashSet<Vector3Int>();

            Vector3Int startPosition = new Vector3Int(startX, startY, 0);

            frontier.Add(startPosition);

            int placed = 0;

            while (frontier.Count > 0 && placed < targetSize)
            {
                int index = random.Next(frontier.Count);
                Vector3Int position = frontier[index];

                frontier.RemoveAt(index);

                if (!visited.Add(position))
                    continue;

                if (position.x < 1 ||
                    position.x >= worldWidth - 1 ||
                    position.y < 1)
                    continue;

                if (groundTilemap.GetTile(position) != stoneTile)
                    continue;

                groundTilemap.SetTile(position, oreTile);
                placed++;

                // Добавляем соседние клетки для роста жилы
                Vector3Int[] directions =
                {
                Vector3Int.right,
                Vector3Int.left,
                Vector3Int.up,
                Vector3Int.down
            };

                foreach (Vector3Int direction in directions)
                {
                    Vector3Int neighbor = position + direction;

                    if (!visited.Contains(neighbor) &&
                        random.NextDouble() < 0.75)
                    {
                        frontier.Add(neighbor);
                    }
                }
            }
        }
    }
}
