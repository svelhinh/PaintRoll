using System.Collections.Generic;
using UnityEngine;

public sealed class MovementResult
{
    private readonly List<Vector2Int> path;

    public Vector2Int StartPosition { get; }
    public Vector2Int TargetPosition { get; }
    public IReadOnlyList<Vector2Int> Path => path;
    public bool CanMove => path.Count > 0;

    public MovementResult(Vector2Int startPosition, List<Vector2Int> path)
    {
        StartPosition = startPosition;
        this.path = path ?? new List<Vector2Int>();

        TargetPosition = CanMove
            ? this.path[this.path.Count - 1]
            : startPosition;
    }
}