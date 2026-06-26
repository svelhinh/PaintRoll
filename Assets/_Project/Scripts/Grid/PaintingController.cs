using UnityEngine;

public class PaintingController : MonoBehaviour
{
    [SerializeField] private bool logPainting = false;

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
}