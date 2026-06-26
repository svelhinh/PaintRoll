using UnityEngine;

public class RollerMovementController : MonoBehaviour
{
    private RollerController roller;
    private GridManager gridManager;

    public void Initialize(RollerController rollerController, GridManager grid)
    {
        roller = rollerController;
        gridManager = grid;
    }

    public MovementResult CalculateMovement(Vector2Int direction)
    {
        if (roller == null || gridManager == null)
        {
            Debug.LogWarning("Cannot calculate movement: movement controller is not initialized.");
            return null;
        }

        return MovementCalculator.Calculate(
            roller.CurrentGridPosition,
            direction,
            gridManager
        );
    }
}