using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelData
{
    private readonly List<Vector2Int> obstacles;

    public int Id { get; }
    public string Name { get; }
    public int Width { get; }
    public int Height { get; }
    public Vector2Int StartPosition { get; }
    public IReadOnlyList<Vector2Int> Obstacles => obstacles;

    public LevelData(
        int id,
        string levelName,
        int width,
        int height,
        Vector2Int startPosition,
        List<Vector2Int> obstacles
    )
    {
        this.Id = id;
        this.Name = levelName;
        this.Width = width;
        this.Height = height;
        this.StartPosition = startPosition;
        this.obstacles = obstacles ?? new List<Vector2Int>();
    }
}