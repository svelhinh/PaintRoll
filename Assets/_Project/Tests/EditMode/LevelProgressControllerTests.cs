using System.Collections;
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
}
