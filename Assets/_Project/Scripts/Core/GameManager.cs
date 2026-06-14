using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    void Start()
    {
        LevelData testLevel = LevelLibrary.GetTestLevel();

        Debug.Log($"Loaded level: {testLevel.levelName}");
        Debug.Log($"Grid size: {testLevel.width}x{testLevel.height}");

        gridManager.GenerateGrid(testLevel);
    }
}
