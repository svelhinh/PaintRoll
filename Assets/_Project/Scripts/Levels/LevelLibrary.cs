using System.Collections.Generic;
using UnityEngine;

public static class LevelLibrary
{
    public static LevelData GetTestLevel()
    {
        return new LevelData(
            id: 1,
            name: "Test Level",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>()
        );
    }

    public static List<LevelData> GetPrototypeLevels()
    {
        return new List<LevelData>
    {
        new LevelData(
            id: 1,
            name: "Level 1",
            width: 2,
            height: 2,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>()
        ),

        new LevelData(
            id: 2,
            name: "Level 2",
            width: 3,
            height: 3,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>
            {
                new Vector2Int(1, 1)
            }
        ),

        new LevelData(
            id: 3,
            name: "Level 3",
            width: 4,
            height: 4,
            startPosition: new Vector2Int(0, 0),
            obstacles: new List<Vector2Int>
            {
                new Vector2Int(0, 3),
                new Vector2Int(2, 1)
            }
        )
    };
    }
}