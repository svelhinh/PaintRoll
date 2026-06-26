using UnityEngine;

public class LevelProgressController : MonoBehaviour
{
    [SerializeField] private bool logProgress = false;

    public int PaintableCellsCount { get; private set; }
    public int PaintedCellsCount { get; private set; }
    public bool IsLevelComplete => PaintedCellsCount >= PaintableCellsCount;

    public void Initialize(LevelData levelData)
    {
        PaintableCellsCount = CalculatePaintableCellsCount(levelData);
        PaintedCellsCount = 0;

        if (logProgress)
        {
            Debug.Log($"Painted: {PaintedCellsCount} / {PaintableCellsCount}");
        }
    }

    private int CalculatePaintableCellsCount(LevelData levelData)
    {
        int totalCells = levelData.Width * levelData.Height;
        int validObstacleCount = 0;

        foreach (Vector2Int obstaclePosition in levelData.Obstacles)
        {
            bool isInsideGrid =
                obstaclePosition.x >= 0 &&
                obstaclePosition.x < levelData.Width &&
                obstaclePosition.y >= 0 &&
                obstaclePosition.y < levelData.Height;

            if (isInsideGrid)
            {
                validObstacleCount++;
            }
        }

        return totalCells - validObstacleCount;
    }

    public void AddPaintedCells(int newlyPaintedCellsCount)
    {
        if (newlyPaintedCellsCount <= 0)
        {
            return;
        }

        PaintedCellsCount += newlyPaintedCellsCount;

        if (PaintedCellsCount > PaintableCellsCount)
        {
            Debug.LogWarning(
                $"Painted cells count exceeded total: {PaintedCellsCount} / {PaintableCellsCount}"
            );

            PaintedCellsCount = PaintableCellsCount;
        }

        if (logProgress)
        {
            Debug.Log($"Painted: {PaintedCellsCount} / {PaintableCellsCount}");
        }
    }
}