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
        return MovementCalculator.Calculate(
            roller.CurrentGridPosition,
            direction,
            gridManager
        );
    }
}