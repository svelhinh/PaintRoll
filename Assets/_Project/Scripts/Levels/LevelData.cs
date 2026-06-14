using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelData
{
    public int id;
    public string levelName;
    public int width;
    public int height;
    public Vector2Int startPosition;
    public List<Vector2Int> obstacles;

    public LevelData(
        int id,
        string levelName,
        int width,
        int height,
        Vector2Int startPosition,
        List<Vector2Int> obstacles
    )
    {
        this.id = id;
        this.levelName = levelName;
        this.width = width;
        this.height = height;
        this.startPosition = startPosition;
        this.obstacles = obstacles;
    }
}