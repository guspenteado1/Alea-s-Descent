using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    private CellData[,] m_BoardData;
    private Tilemap m_Tilemap;
    private Grid m_Grid;
    private List<Vector2Int> m_EmptyCellsList;
    
    private Color m_CurrentLevelTint = Color.white;

    public int Width;
    public int Height;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;

    public FoodObject[] FoodPrefabs;
    public WallObject WallPrefab;
    public Enemy[] EnemyPrefabs;
    public CoinObject[] CoinPrefabs;
    public TreasureObject TreasurePrefab;
    public ExitCellObject ExitCellPrefab;
    
    public NPC[] NPCPrefabs;

    public int BackgroundPadding = 20;

    private Vector2Int m_PlayerSpawnCoord = new Vector2Int(1, 1);
    private Vector2Int m_ExitCoord;
    private const int MIN_DISTANCE = 3;

    public Vector2Int ExitCoord { get { return m_ExitCoord; } }

    public void Init(int width, int height, int level)
    {
        this.Width = width;
        this.Height = height;
        m_ExitCoord = new Vector2Int(Width - 2, Height - 2);

        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_Grid = GetComponentInChildren<Grid>();
        
        float darknessPerLevel = 0.07f; 
        float tintValue = 1.0f - (darknessPerLevel * (level - 1));
        tintValue = Mathf.Max(0.2f, tintValue); 
        m_CurrentLevelTint = new Color(tintValue, tintValue, tintValue, 1.0f);

        if (m_Tilemap != null)
        {
            m_Tilemap.color = m_CurrentLevelTint;
        }
        
        m_EmptyCellsList = new List<Vector2Int>();
        m_BoardData = new CellData[Width, Height];

        int totalSpawnableCells = (Width - 2) * (Height - 2);

        float spawnRateMultiplier = 1.0f;
        if (GameManager.Instance != null)
        {
            spawnRateMultiplier = GameManager.Instance.SpawnRateMultiplier;
        }
        
        int wallCount = Mathf.RoundToInt((float)totalSpawnableCells / 6.0f);
        
        int baseFoodCount = Mathf.RoundToInt((float)totalSpawnableCells / 6.0f * spawnRateMultiplier);
        int scarcity = level / 5;
        int foodCount = Mathf.Max(5, baseFoodCount - scarcity);


        int coinCount = Mathf.RoundToInt((float)totalSpawnableCells / 7.0f * spawnRateMultiplier);


        int minX = -BackgroundPadding;
        int maxX = Width + BackgroundPadding;
        int minY = -BackgroundPadding;
        int maxY = Height + BackgroundPadding;

        if (WallTiles == null || WallTiles.Length == 0)
        {
            Debug.LogError("The 'WallTiles' array is empty! Please assign tiles to the BoardManager prefab in the Inspector.");
            return;
        }
        for (int y = minY; y < maxY; ++y)
        {
            for (int x = minX; x < maxX; ++x)
            {
                Tile tile = WallTiles[Random.Range(0, WallTiles.Length)];
                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }

        if (GroundTiles == null || GroundTiles.Length == 0)
        {
            Debug.LogError("The 'GroundTiles' array is empty! Please assign tiles to the BoardManager prefab in the Inspector.");
            return;
        }
        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                Tile tile;
                m_BoardData[x, y] = new CellData();

                if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                {
                    tile = WallTiles[Random.Range(0, WallTiles.Length)];
                    m_BoardData[x, y].Passable = false;
                }
                else
                {
                    tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                    m_BoardData[x, y].Passable = true;
                    m_EmptyCellsList.Add(new Vector2Int(x, y));
                }

                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }

        m_EmptyCellsList.Remove(m_PlayerSpawnCoord);
        
        AddObject(Instantiate(ExitCellPrefab), m_ExitCoord);
        m_EmptyCellsList.Remove(m_ExitCoord);

        GenerateWall(wallCount);
        GenerateFood(foodCount);
        GenerateEnemies();
        GenerateCoins(coinCount);
        
        int treasureCount = 1; 
        
        if (level >= 2 && level <= 5)
        {
            treasureCount = 2;
        }
        else if (level >= 6 && level <= 10)
        {
            treasureCount = Random.Range(2, 4);
        }
        else if (level > 10)
        {
            treasureCount = Random.Range(3, 5);
        }
        
        GenerateTreasure(treasureCount);
        
        GeneratePotions();
        GenerateNPC();
    }

    private bool IsCellSafe(Vector2Int coord, int minDistance)
    {
        int distToSpawn = Mathf.Abs(coord.x - m_PlayerSpawnCoord.x) + Mathf.Abs(coord.y - m_PlayerSpawnCoord.y);
        if (distToSpawn < minDistance)
        {
            return false;
        }

        int distToExit = Mathf.Abs(coord.x - m_ExitCoord.x) + Mathf.Abs(coord.y - m_ExitCoord.y);
        if (distToExit < minDistance)
        {
            return false;
        }

        return true;
    }


    void AddObject(CellObject objectInstance, Vector2Int coord)
    {
        objectInstance.Init(coord);
        objectInstance.transform.position = CellToWorld(coord);
        CellData data = m_BoardData[coord.x, coord.y];
        data.ContainedObject = objectInstance;

        SpriteRenderer spriteRenderer = objectInstance.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = m_CurrentLevelTint;
        }
        else
        {
            SpriteRenderer childSprite = objectInstance.GetComponentInChildren<SpriteRenderer>();
            if (childSprite != null)
            {
                childSprite.color = m_CurrentLevelTint;
            }
        }
    }
    
    void GenerateNPC()
    {
        if (NPCPrefabs == null || NPCPrefabs.Length == 0)
        {
            Debug.LogWarning("NPCPrefabs are not configured. NPC will not be generated.");
            return;
        }

        if (m_EmptyCellsList.Count == 0)
        {
            Debug.LogWarning("No empty cells to generate the NPC.");
            return;
        }

        Vector2Int coord = Vector2Int.zero;
        int foundIndex = -1;
        int attempts = m_EmptyCellsList.Count;
        for (int i = 0; i < attempts; i++)
        {
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int potentialCoord = m_EmptyCellsList[randomIndex];
            
            if (IsCellSafe(potentialCoord, MIN_DISTANCE))
            {
                coord = potentialCoord;
                foundIndex = randomIndex;
                break;
            }
        }

        if (foundIndex == -1)
        {
            Debug.LogWarning($"Could not find a safe spot for the NPC (min dist {MIN_DISTANCE}). Generating in an unsafe location.");
            if (m_EmptyCellsList.Count > 0)
            {
                 coord = m_EmptyCellsList[Random.Range(0, m_EmptyCellsList.Count)];
            } else {
                 return;
            }
        }
        
        m_EmptyCellsList.Remove(coord);

        int randomNPCTypeIndex = Random.Range(0, NPCPrefabs.Length);
        NPC prefabToSpawn = NPCPrefabs[randomNPCTypeIndex];

        AddObject(Instantiate(prefabToSpawn), coord);
    }

    void GenerateWall(int wallCount)
    {
        
        for (int i = 0; i < wallCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) break;
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);
            AddObject(Instantiate(WallPrefab), coord);
        }
    }

    void GenerateTreasure(int count)
    {
        if (TreasurePrefab == null)
        {
            Debug.LogWarning("TreasurePrefab not configured in BoardManager!");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                Debug.LogWarning("Not enough empty cells to generate treasure");
                break;
            }

            Vector2Int coord = Vector2Int.zero;
            int foundIndex = -1;
            int attempts = m_EmptyCellsList.Count;

            for (int j = 0; j < attempts; j++)
            {
                int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
                Vector2Int potentialCoord = m_EmptyCellsList[randomIndex];
                
                if (IsCellSafe(potentialCoord, MIN_DISTANCE))
                {
                    coord = potentialCoord;
                    foundIndex = randomIndex;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                 Debug.LogWarning($"Could not find a safe spot for Treasure {i+1} (min dist {MIN_DISTANCE}). Generating in an unsafe location.");
                 if (m_EmptyCellsList.Count > 0)
                 {
                     coord = m_EmptyCellsList[Random.Range(0, m_EmptyCellsList.Count)];
                 } else {
                     return;
                 }
            }
            
            m_EmptyCellsList.Remove(coord);

            AddObject(Instantiate(TreasurePrefab), coord);
        }
    }
    
    void GenerateFood(int foodCount)
    {
        if (FoodPrefabs == null || FoodPrefabs.Length == 0)
        {
            Debug.LogError("FoodPrefabs array not configured in BoardManager!");
            return;
        }
        
        for (int i = 0; i < foodCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                Debug.LogWarning("Not enough empty cells to generate food");
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            int randomFoodIndex = Random.Range(0, FoodPrefabs.Length);
            FoodObject prefabToSpawn = FoodPrefabs[randomFoodIndex];

            AddObject(Instantiate(prefabToSpawn), coord);
        }
    }

    void GenerateCoins(int coinCount)
    {
        if (CoinPrefabs == null || CoinPrefabs.Length == 0)
        {
            Debug.LogWarning("CoinPrefabs array not configured in BoardManager!");
            return;
        }
        
        for (int i = 0; i < coinCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                Debug.LogWarning("Not enough empty cells to generate coins");
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            int randomCoinIndex = Random.Range(0, CoinPrefabs.Length);
            CoinObject prefabToSpawn = CoinPrefabs[randomCoinIndex];

            AddObject(Instantiate(prefabToSpawn), coord);
        }
    }
    void GeneratePotions()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        List<PotionObject> prefabsToSpawn = GameManager.Instance.GetPotionsToSpawn();

        if (prefabsToSpawn == null || prefabsToSpawn.Count == 0)
        {
            return;
        }

        foreach (PotionObject prefabToSpawn in prefabsToSpawn)
        {
            if (prefabToSpawn == null) continue;

            if (m_EmptyCellsList.Count == 0)
            {
                Debug.LogWarning("Not enough empty cells to generate potions");
                break;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);
            AddObject(Instantiate(prefabToSpawn), coord);
        }
    }
    
    void GenerateEnemies()
    {
        if (EnemyPrefabs == null || EnemyPrefabs.Length == 0) return;
        if (GameManager.Instance == null) return;

        int enemyCount = GameManager.Instance.EnemiesToSpawn; 

        if (GameManager.Instance.CurrentLevel == 1)
        {
            int attempts = GameManager.Instance.TotalGameAttempts;
            if (attempts == 1) enemyCount = 0;
            else if (attempts == 2) enemyCount = 1;
            else enemyCount = 2;
        }

        for (int i = 0; i < enemyCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) break;

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            Enemy prefabToSpawn = EnemyPrefabs[Random.Range(0, EnemyPrefabs.Length)];
            Enemy enemyInstance = Instantiate(prefabToSpawn);
            
            if (GameManager.Instance != null)
            {
                enemyInstance.Init(coord, GameManager.Instance.CurrentLevel); 
            }

            AddObject(enemyInstance, coord);
        }
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }

        return m_BoardData[cellIndex.x, cellIndex.y];
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    public void Clean()
    {
        if (m_BoardData == null)
            return;

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];
                if (cellData.ContainedObject != null)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                }
            }
        }

        int minX = -BackgroundPadding;
        int maxX = Width + BackgroundPadding;
        int minY = -BackgroundPadding;
        int maxY = Height + BackgroundPadding;

        for (int y = minY; y < maxY; ++y)
        {
            for (int x = minX; x < maxX; ++x)
            {
                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    public void ClearAllEnemies()
    {
        if (m_BoardData == null) return;

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                CellData cellData = m_BoardData[x, y];
                
                if (cellData.ContainedObject != null && cellData.ContainedObject is Enemy)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                    cellData.ContainedObject = null;
                }
            }
        }
    }
    public void SpawnBossAtRandomLocation(BossObject bossPrefab)
    {
    if (bossPrefab == null || m_EmptyCellsList.Count == 0) return;

    int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
    Vector2Int coord = m_EmptyCellsList[randomIndex];
    m_EmptyCellsList.RemoveAt(randomIndex);

    BossObject bossInstance = Instantiate(bossPrefab);
    AddObject(bossInstance, coord);
    
    Debug.Log($"Le Boss spawn en {coord} !");
    }

public void InitBossLevel(int width, int height, BossObject bossPrefab)
    {
        Clean();

        this.Width = width;
        this.Height = height;
    
        m_EmptyCellsList = new List<Vector2Int>();
        m_BoardData = new CellData[Width, Height];

        if (m_Tilemap != null) m_Tilemap.color = new Color(0.6f, 0.4f, 0.4f);

        for (int y = -BackgroundPadding; y < Height + BackgroundPadding; ++y)
        {
            for (int x = -BackgroundPadding; x < Width + BackgroundPadding; ++x)
            {
                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    Tile tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                    m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
                
                    m_BoardData[x, y] = new CellData();
                    m_BoardData[x, y].Passable = true;
                
                    if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                    {
                        Tile wallTile = WallTiles[Random.Range(0, WallTiles.Length)];
                        m_Tilemap.SetTile(new Vector3Int(x, y, 0), wallTile);
                        m_BoardData[x, y].Passable = false;
                    }
                }
                else
                {
                    Tile tile = WallTiles[Random.Range(0, WallTiles.Length)];
                    m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
                }
            }
        }
        
        m_CurrentLevelTint = Color.white;
        if (bossPrefab != null)
        {
            Vector2Int centerCoord = new Vector2Int(Width / 2, Height / 2);
            BossObject bossInstance = Instantiate(bossPrefab);
            AddObject(bossInstance, centerCoord);
        }   
    }

}