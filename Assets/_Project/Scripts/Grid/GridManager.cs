using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gridRoot;
    [SerializeField] private GridCell cellPrefab;

    [Header("Settings")]
    [SerializeField] private float cellSize = 1f;

    private readonly Dictionary<Vector2Int, GridCell> cells = new();

    public void GenerateGrid(LevelData levelData)
    {
        ClearGrid();

        Vector3 gridOffset = CalculateGridOffset(levelData.width, levelData.height);

        for (int y = 0; y < levelData.height; y++)
        {
            for (int x = 0; x < levelData.width; x++)
            {
                Vector2Int gridPosition = new Vector2Int(x, y);
                bool isObstacle = levelData.obstacles.Contains(gridPosition);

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

    public Vector3 GetCellWorldPosition(Vector2Int gridPosition)
    {
        if (cells.TryGetValue(gridPosition, out GridCell cell))
        {
            return cell.transform.position;
        }

        Debug.LogError($"No cell found at position {gridPosition}");
        return Vector3.zero;
    }

    public void PaintCell(Vector2Int gridPosition)
    {
        if (cells.TryGetValue(gridPosition, out GridCell cell))
        {
            cell.Paint();
            return;
        }

        Debug.LogWarning($"Cannot paint cell at position {gridPosition}: cell not found.");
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

        for (int i = gridRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(gridRoot.GetChild(i).gameObject);
        }
    }
}