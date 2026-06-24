using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour, IGridWalkability
{
    [Header("References")]
    [SerializeField] private Transform gridRoot;
    [SerializeField] private GridCell cellPrefab;

    [Header("Settings")]
    [SerializeField] private float cellSize = 1f;

    private readonly Dictionary<Vector2Int, GridCell> cells = new Dictionary<Vector2Int, GridCell>();

    public void GenerateGrid(LevelData levelData)
    {
        ClearGrid();

        HashSet<Vector2Int> obstaclePositions = new HashSet<Vector2Int>(levelData.Obstacles);
        Vector3 gridOffset = CalculateGridOffset(levelData.Width, levelData.Height);

        for (int y = 0; y < levelData.Height; y++)
        {
            for (int x = 0; x < levelData.Width; x++)
            {
                Vector2Int gridPosition = new Vector2Int(x, y);
                bool isObstacle = obstaclePositions.Contains(gridPosition);

                GridCell cell = Instantiate(cellPrefab, gridRoot);
                cell.name = isObstacle ? $"Cell_{x}_{y}_Obstacle" : $"Cell_{x}_{y}";
                cell.transform.localPosition = gridOffset + new Vector3(x * cellSize, y * cellSize, 0);
                cell.Initialize(gridPosition, isObstacle);
                cells.Add(gridPosition, cell);
            }
        }
    }

    public bool TryGetCell(Vector2Int gridPosition, out GridCell cell)
    {
        return cells.TryGetValue(gridPosition, out cell);
    }

    public bool HasCell(Vector2Int gridPosition)
    {
        return cells.ContainsKey(gridPosition);
    }

    public bool IsWalkable(Vector2Int gridPosition)
    {
        return cells.TryGetValue(gridPosition, out GridCell cell) && !cell.IsObstacle;
    }

    public Vector3 GetCellWorldPosition(Vector2Int gridPosition)
    {
        if (cells.TryGetValue(gridPosition, out GridCell cell))
        {
            return cell.transform.position;
        }

        Debug.LogError($"No cell found at position {gridPosition}");
        return Vector3.zero;
    }

    public bool PaintCell(Vector2Int gridPosition, bool playFeedback = true)
    {
        if (cells.TryGetValue(gridPosition, out GridCell cell))
        {
            return cell.Paint(playFeedback);
        }

        Debug.LogWarning($"Cannot paint cell at position {gridPosition}: cell not found.");
        return false;
    }

    public int PaintCells(IEnumerable<Vector2Int> gridPositions, bool playFeedback = true)
    {
        int newlyPaintedCellsCount = 0;

        foreach (Vector2Int gridPosition in gridPositions)
        {
            if (PaintCell(gridPosition, playFeedback))
            {
                newlyPaintedCellsCount++;
            }
        }

        return newlyPaintedCellsCount;
    }

    private Vector3 CalculateGridOffset(int width, int height)
    {
        float offsetX = -((width - 1) * cellSize) * 0.5f;
        float offsetY = -((height - 1) * cellSize) * 0.5f;

        return new Vector3(offsetX, offsetY, 0);
    }

    private void ClearGrid()
    {
        cells.Clear();

        if (gridRoot == null)
        {
            return;
        }

        for (int i = gridRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(gridRoot.GetChild(i).gameObject);
        }
    }
}