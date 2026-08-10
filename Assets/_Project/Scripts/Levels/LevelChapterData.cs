using System.Collections.Generic;

public class LevelChapterData
{
    public string Title { get; }
    public List<int> LevelIndices { get; }

    public LevelChapterData(string title, List<int> levelIndices)
    {
        Title = title;
        LevelIndices = levelIndices;
    }
}