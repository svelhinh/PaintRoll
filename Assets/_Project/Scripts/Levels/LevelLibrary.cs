using System.Collections.Generic;
using UnityEngine;

public static class LevelLibrary
{
    public static List<LevelData> GetGameLevels()
    {
        return new List<LevelData>
        {
            new LevelData(
                id: 1,
                name: "Level 1",
                width: 1,
                height: 3,
                startPosition: new Vector2Int(0, 0),
                obstacles: new List<Vector2Int>()
            ),

            new LevelData(
                id: 2,
                name: "Level 2",
                width: 2,
                height: 2,
                startPosition: new Vector2Int(0, 0),
                obstacles: new List<Vector2Int>()
            ),

            new LevelData(
                id: 3,
                name: "Level 3",
                width: 3,
                height: 2,
                startPosition: new Vector2Int(0, 1),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(2, 1)
                }
            ),

            new LevelData(
                id: 4,
                name: "Level 4",
                width: 4,
                height: 4,
                startPosition: new Vector2Int(0, 0),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(0, 3),
                    new Vector2Int(3, 2)
                }
            ),

            new LevelData(
                id: 5,
                name: "Level 5",
                width: 4,
                height: 4,
                startPosition: new Vector2Int(2, 1),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(0, 3)
                }
            ),

            new LevelData(
                id: 6,
                name: "Level 6",
                width: 4,
                height: 4,
                startPosition: new Vector2Int(0, 2),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(2, 2),
                    new Vector2Int(0, 0)
                }
            ),

            new LevelData(
                id: 7,
                name: "Level 7",
                width: 4,
                height: 4,
                startPosition: new Vector2Int(1, 1),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(3, 3),
                    new Vector2Int(1, 2),
                    new Vector2Int(3, 0)
                }
            ),

            new LevelData(
                id: 8,
                name: "Level 8",
                width: 5,
                height: 5,
                startPosition: new Vector2Int(1, 3),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(4, 4),
                    new Vector2Int(2, 3),
                    new Vector2Int(1, 1),
                    new Vector2Int(2, 1),
                    new Vector2Int(4, 1)
                }
            ),

            new LevelData(
                id: 9,
                name: "Level 9",
                width: 5,
                height: 5,
                startPosition: new Vector2Int(2, 2),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(4, 4),
                    new Vector2Int(0, 2),
                    new Vector2Int(0, 1),
                    new Vector2Int(2, 0)
                }
            ),

            new LevelData(
                id: 10,
                name: "Level 10",
                width: 6,
                height: 5,
                startPosition: new Vector2Int(2, 2),
                obstacles: new List<Vector2Int>
                {
                    new Vector2Int(2, 4),
                    new Vector2Int(4, 4),
                    new Vector2Int(5, 4),
                    new Vector2Int(0, 3),
                    new Vector2Int(4, 3),
                    new Vector2Int(1, 0),
                    new Vector2Int(4, 0),
                    new Vector2Int(5, 0)
                }
            )
        };
    }

    public static List<LevelChapterData> GetLevelChapters()
    {
        return new List<LevelChapterData>
    {
        new LevelChapterData("Chapter 1", new List<int> { 0, 1, 2, 3, 4 }),
        new LevelChapterData("Chapter 2", new List<int> { 5, 6, 7, 8, 9 }),
    };
    }
}