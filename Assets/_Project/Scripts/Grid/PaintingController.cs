using UnityEngine;

public class PaintingController : MonoBehaviour
{
    [SerializeField] private bool logPainting = true;

    private GridManager gridManager;

    public void Initialize(GridManager grid)
    {
        gridManager = grid;
    }

    public bool PaintCell(Vector2Int gridPosition, bool playFeedback = true)
    {
        if (gridManager == null)
        {
            Debug.LogWarning("Cannot paint cell: PaintingController is not initialized.");
            return false;
        }

        bool wasPainted = gridManager.PaintCell(gridPosition, playFeedback);

        if (logPainting && wasPainted)
        {
            Debug.Log($"Painted cell: {gridPosition}");
        }

        return wasPainted;
    }

    public int PaintMovementPath(MovementResult movementResult, bool playFeedback = true)
    {
        if (gridManager == null)
        {
            Debug.LogWarning("Cannot paint movement path: PaintingController is not initialized.");
            return 0;
        }

        if (movementResult == null || !movementResult.CanMove)
        {
            return 0;
        }

        int paintedCellsCount = gridManager.PaintCells(movementResult.Path, playFeedback);

        if (logPainting && paintedCellsCount > 0)
        {
            Debug.Log($"Painted {paintedCellsCount} new cell(s).");
        }

        return paintedCellsCount;
    }
}