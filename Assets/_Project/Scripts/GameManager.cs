using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    void Start()
    {
        LevelData testLevel = LevelLibrary.GetTestLevel();

        Debug.Log($"Loaded level: {testLevel.levelName}");
        Debug.Log($"Grid size: {testLevel.width}x{testLevel.height}");
        Debug.Log($"Start position: {testLevel.startPosition}");
        Debug.Log($"Obstacles count: {testLevel.obstacles.Count}");

        Debug.Log("Paint Roll - Game started");

        if (gridManager == null)
        {
            Debug.LogWarning("GridManager is not assigned yet.");
        }
    }
}
