using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MovementCalculatorTests
{
    private sealed class FakeGridWalkability : IGridWalkability
    {
        private readonly int width;
        private readonly int height;
        private readonly HashSet<Vector2Int> obstacles;

        public FakeGridWalkability(int width, int height, params Vector2Int[] obstacles)
        {
            this.width = width;
            this.height = height;
            this.obstacles = new HashSet<Vector2Int>(obstacles);
        }

        public bool IsWalkable(Vector2Int gridPosition)
        {
            bool isInsideGrid =
                gridPosition.x >= 0 &&
                gridPosition.x < width &&
                gridPosition.y >= 0 &&
                gridPosition.y < height;

            if (!isInsideGrid)
            {
                return false;
            }

            return !obstacles.Contains(gridPosition);
        }
    }

    [Test]
    public void FakeGridWalkability_IsWorking()
    {
        FakeGridWalkability grid = new FakeGridWalkability(
            width: 3,
            height: 3,
            obstacles: new Vector2Int(1, 1)
        );

        Assert.IsTrue(grid.IsWalkable(new Vector2Int(0, 0)));
        Assert.IsFalse(grid.IsWalkable(new Vector2Int(1, 1)));
        Assert.IsFalse(grid.IsWalkable(new Vector2Int(3, 0)));
    }

    [Test]
    public void Calculate_WhenMovingTowardGridEdge_StopsAtLastValidCell()
    {
        FakeGridWalkability grid = new FakeGridWalkability(width: 3, height: 1);

        MovementResult result = MovementCalculator.Calculate(
            startPosition: new Vector2Int(0, 0),
            direction: Vector2Int.right,
            gridWalkability: grid
        );

        Assert.IsTrue(result.CanMove);
        Assert.AreEqual(new Vector2Int(2, 0), result.TargetPosition);
        Assert.AreEqual(2, result.Path.Count);
        Assert.AreEqual(new Vector2Int(1, 0), result.Path[0]);
        Assert.AreEqual(new Vector2Int(2, 0), result.Path[1]);
    }

    [Test]
    public void Calculate_WhenObstacleIsInDirection_StopsBeforeObstacle()
    {
        FakeGridWalkability grid = new FakeGridWalkability(
            width: 4,
            height: 1,
            obstacles: new Vector2Int(2, 0)
        );

        MovementResult result = MovementCalculator.Calculate(
            startPosition: new Vector2Int(0, 0),
            direction: Vector2Int.right,
            gridWalkability: grid
        );

        Assert.IsTrue(result.CanMove);
        Assert.AreEqual(new Vector2Int(1, 0), result.TargetPosition);
        Assert.AreEqual(1, result.Path.Count);
        Assert.AreEqual(new Vector2Int(1, 0), result.Path[0]);
    }

    [Test]
    public void Calculate_WhenNextCellIsBlocked_ReturnsImpossibleMovement()
    {
        FakeGridWalkability grid = new FakeGridWalkability(
            width: 3,
            height: 1,
            obstacles: new Vector2Int(1, 0)
        );

        MovementResult result = MovementCalculator.Calculate(
            startPosition: new Vector2Int(0, 0),
            direction: Vector2Int.right,
            gridWalkability: grid
        );

        Assert.IsFalse(result.CanMove);
        Assert.AreEqual(new Vector2Int(0, 0), result.TargetPosition);
        Assert.AreEqual(0, result.Path.Count);
    }

}