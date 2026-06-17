using System.Collections.Generic;
using UnityEngine;

public static class LevelLibrary
{
    public static LevelData GetTestLevel()
    {
        return new LevelData(
            id: 1,
            levelName: "Test Level",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>()
        );
    }
}