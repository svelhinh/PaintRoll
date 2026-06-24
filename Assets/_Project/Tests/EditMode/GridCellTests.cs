using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GridCellTests
{
    [Test]
    public void Paint_WhenCellIsAlreadyPainted_ReturnsFalseSecondTime()
    {
        GameObject gameObject = new GameObject("GridCell");
        GridCell gridCell = gameObject.AddComponent<GridCell>();

        bool firstPaintResult = gridCell.Paint(playFeedback: false);
        bool secondPaintResult = gridCell.Paint(playFeedback: false);

        Assert.IsTrue(firstPaintResult);
        Assert.IsFalse(secondPaintResult);

        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void Paint_WhenCellIsObstacle_ReturnsFalse()
    {
        GameObject gameObject = new GameObject("GridCell");
        GridCell gridCell = gameObject.AddComponent<GridCell>();

        gridCell.Initialize(
            gridPosition: new Vector2Int(0, 0),
            isObstacle: true
        );

        bool paintResult = gridCell.Paint(playFeedback: false);

        Assert.IsFalse(paintResult);
        Assert.IsFalse(gridCell.IsPainted);

        Object.DestroyImmediate(gameObject);
    }
}
