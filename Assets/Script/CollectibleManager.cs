using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns collectibles at random positions on a simple integer grid.
/// The grid is defined by width/height and a cell size. The manager
/// avoids spawning multiple collectibles in the same cell.
/// </summary>
public class CollectibleManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject[] phaseAreas; // Assign the 3 tilemap GameObjects here (one per phase)
    [SerializeField] private float cellSize = 1f; // world units per cell
    [SerializeField] private float collectibleZOffset = -1f; // Z position for collectibles (negative = in front of tilemap)
    private Collider2D currentGridBounds; // The currently active phase area's collider
    private int gridWidth = 10;
    private int gridHeight = 6;
    private Vector3 gridOrigin = Vector3.zero;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f; // seconds between spawns
    [SerializeField] private int maxCollectibles = 10; // cap on active collectibles

    [Header("Collectible Prefabs")]
    [SerializeField] private GameObject type1Prefab; // "prefab" for Type 1 (score)
    [SerializeField] private GameObject type2Prefab; // "prefab" for Type 2 (boss damage)
    [SerializeField] private GameObject type3Prefab; // "prefab" for Type 3 (heal)

    // Internal tracking of occupied grid cells
    private HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

    // Track instantiated collectibles so we can enforce max count
    private List<GameObject> activeCollectibles = new List<GameObject>();

    private void Start()
    {
        UpdateGridBoundsFromActivePhase();
        StartCoroutine(SpawnLoop());
    }

    private void Update()
    {
        // Refresh grid bounds in case phase changed (tilemap was swapped)
        UpdateGridBoundsFromActivePhase();
    }

    /// <summary>
    /// Finds the active tilemap/phase area and extracts its spawn bounds.
    /// Looks for a child GameObject named "SpawnArea" with a Collider2D component.
    /// Called at Start and during Update to handle phase transitions.
    /// </summary>
    private void UpdateGridBoundsFromActivePhase()
    {
        if (phaseAreas == null || phaseAreas.Length == 0)
        {
            Debug.LogWarning("CollectibleManager: phaseAreas array is empty!");
            return;
        }

        // Find the first active GameObject in the phaseAreas array
        Collider2D activeCollider = null;
        foreach (GameObject area in phaseAreas)
        {
            if (area != null && area.activeSelf)
            {
                // First, try to find a child GameObject named "SpawnArea"
                Transform spawnAreaTransform = area.transform.Find("SpawnArea");
                if (spawnAreaTransform != null)
                {
                    activeCollider = spawnAreaTransform.GetComponent<Collider2D>();
                }

                // Fallback: use collider on the tilemap itself
                if (activeCollider == null)
                {
                    activeCollider = area.GetComponent<Collider2D>();
                }

                if (activeCollider != null) break;
            }
        }

        // If no active collider found, skip update
        if (activeCollider == null)
        {
            Debug.LogWarning("CollectibleManager: No active spawn area found. Create a child GameObject named 'SpawnArea' with a Collider2D on each tilemap phase.");
            return;
        }

        // Only recalculate if the active phase changed
        if (currentGridBounds == activeCollider) return;

        currentGridBounds = activeCollider;
        Bounds bounds = activeCollider.bounds;
        gridOrigin = bounds.min;
        gridWidth = Mathf.Max(1, Mathf.RoundToInt(bounds.size.x / cellSize));
        gridHeight = Mathf.Max(1, Mathf.RoundToInt(bounds.size.y / cellSize));
        Debug.Log($"CollectibleManager: Using spawn area '{activeCollider.gameObject.name}' at bounds {bounds.min} to {bounds.max}, grid: {gridWidth}x{gridHeight}");
    }

    /// <summary>
    /// Main loop that tries to spawn collectibles at intervals until the cap is reached.
    /// </summary>
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Clean up null entries (destroyed collectibles)
            activeCollectibles.RemoveAll(item => item == null);

            if (activeCollectibles.Count >= maxCollectibles)
                continue;

            // Find a free cell
            Vector2Int? freeCell = FindFreeCell();
            if (!freeCell.HasValue)
                continue; // grid full

            // Choose a random collectible type (1/2/3)
            int choice = Random.Range(1, 4);
            GameObject prefab = null;
            switch (choice)
            {
                case 1: prefab = type1Prefab; break;
                case 2: prefab = type2Prefab; break;
                case 3: prefab = type3Prefab; break;
            }

            if (prefab == null) continue; // missing prefab

            Vector3 worldPos = GridToWorld(freeCell.Value);
            GameObject go = Instantiate(prefab, worldPos, Quaternion.identity, transform);

            // If spawned object has Collectible component, set its grid position
            Collectible c = go.GetComponent<Collectible>();
            if (c != null)
            {
                c.SetGridPosition(freeCell.Value);
            }

            // Register occupancy and track the instance
            RegisterPosition(freeCell.Value);
            activeCollectibles.Add(go);
        }
    }

    /// <summary>
    /// Finds a random free cell on the grid, or null if none available.
    /// </summary>
    private Vector2Int? FindFreeCell()
    {
        // Try a fixed number of random attempts first for efficiency
        for (int attempts = 0; attempts < 20; attempts++)
        {
            int x = Random.Range(0, gridWidth);
            int y = Random.Range(0, gridHeight);
            Vector2Int pos = new Vector2Int(x, y);
            if (!occupied.Contains(pos)) return pos;
        }

        // Fallback: scan for any free cell
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!occupied.Contains(pos)) return pos;
            }
        }

        return null; // no free cells
    }

    /// <summary>
    /// Registers a grid cell as occupied so the manager won't spawn there.
    /// </summary>
    public void RegisterPosition(Vector2Int pos)
    {
        occupied.Add(pos);
    }

    /// <summary>
    /// Unregister a grid cell (called by a collectible when collected/destroyed).
    /// </summary>
    public void UnregisterPosition(Vector2Int pos)
    {
        if (occupied.Contains(pos)) occupied.Remove(pos);
    }

    /// <summary>
    /// Converts grid coordinates (integers) to world position centered in the cell.
    /// Uses collectibleZOffset to position in front of (or behind) the tilemap.
    /// </summary>
    private Vector3 GridToWorld(Vector2Int gridPos)
    {
        float x = gridOrigin.x + (gridPos.x + 0.5f) * cellSize;
        float y = gridOrigin.y + (gridPos.y + 0.5f) * cellSize;
        return new Vector3(x, y, collectibleZOffset);
    }
}
