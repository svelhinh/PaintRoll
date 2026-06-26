using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class LevelProgressControllerTests
{
    [Test]
    public void Progress_WhenAllPaintableCellsArePainted_LevelIsComplete()
    {
        GameObject gameObject = new GameObject("LevelProgressController");
        LevelProgressController progressController = gameObject.AddComponent<LevelProgressController>();

        LevelData levelData = new LevelData(
            id: 1,
            name: "Test Level",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new System.Collections.Generic.List<Vector2Int>
            {
            new Vector2Int(1, 1)
            }
        );

        progressController.Initialize(levelData);

        Assert.AreEqual(3, progressController.PaintableCellsCount);
        Assert.IsFalse(progressController.IsLevelComplete);

        progressController.AddPaintedCells(3);

        Assert.AreEqual(3, progressController.PaintedCellsCount);
        Assert.IsTrue(progressController.IsLevelComplete);

        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void Initialize_WhenObstacleIsOutsideGrid_DoesNotReducePaintableCellCount()
    {
        GameObject gameObject = new GameObject("LevelProgressController");
        LevelProgressController progressController = gameObject.AddComponent<LevelProgressController>();

        LevelData levelData = new LevelData(
            id: 1,
            name: "Test Level",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>
            {
                new Vector2Int(1, 1),
                new Vector2Int(4, 4)
            }
        );

        progressController.Initialize(levelData);

        Assert.AreEqual(3, progressController.PaintableCellsCount);

        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void AddPaintedCells_WhenCountExceedsPaintableCells_ClampsToPaintableCellCount()
    {
        GameObject gameObject = new GameObject("LevelProgressController");
        LevelProgressController progressController = gameObject.AddComponent<LevelProgressController>();

        LevelData levelData = new LevelData(
            id: 1,
            name: "Test Level",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>()
        );

        progressController.Initialize(levelData);

        LogAssert.Expect(
            LogType.Warning,
            "Painted cells count exceeded total: 5 / 4"
        );

        progressController.AddPaintedCells(5);

        Assert.AreEqual(4, progressController.PaintedCellsCount);
        Assert.IsTrue(progressController.IsLevelComplete);

        Object.DestroyImmediate(gameObject);
    }
}
