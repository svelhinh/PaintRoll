using System.Collections.Generic;
using UnityEngine;

public static class MovementCalculator
{
    public static MovementResult Calculate(
        Vector2Int startPosition,
        Vector2Int direction,
        IGridWalkability gridWalkability
    )
    {
        List<Vector2Int> path = new List<Vector2Int>();

        if (direction == Vector2Int.zero || gridWalkability == null)
        {
            return new MovementResult(startPosition, path);
        }

        Vector2Int nextPosition = startPosition + direction;

        while (gridWalkability.IsWalkable(nextPosition))
        {
            path.Add(nextPosition);
            nextPosition += direction;
        }

        return new MovementResult(startPosition, path);
    }
}