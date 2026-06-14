using System.Collections.Generic;
using UnityEngine;

public static class LevelLibrary
{
    public static LevelData GetTestLevel()
    {
        return new LevelData(
            id: 1,
            levelName: "Test Level",
            width: 4,
            height: 4,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>
            {
                new Vector2Int(2, 1)
            }
        );
    }
}