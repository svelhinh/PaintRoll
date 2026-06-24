using UnityEngine;

public class RollerMovementController : MonoBehaviour
{
    [SerializeField] private bool logMoves = true;

    private RollerController roller;
    private GridManager gridManager;

    public void Initialize(RollerController rollerController, GridManager grid)
    {
        roller = rollerController;
        gridManager = grid;
    }

    public MovementResult TryMove(Vector2Int direction)
    {
        if (roller == null || gridManager == null)
        {
            Debug.LogWarning("Cannot move roller: movement controller is not initialized.");
            return null;
        }

        MovementResult movementResult = MovementCalculator.Calculate(
            roller.CurrentGridPosition,
            direction,
            gridManager
        );

        if (!movementResult.CanMove)
        {
            if (logMoves)
            {
                Debug.Log("Move ignored: no valid cell in this direction.");
            }

            return movementResult;
        }

        roller.MoveTo(movementResult.TargetPosition);

        if (logMoves)
        {
            Debug.Log($"Roller moved to: {roller.CurrentGridPosition}");
        }

        return movementResult;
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