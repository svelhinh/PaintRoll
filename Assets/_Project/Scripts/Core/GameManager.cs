using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private RollerController rollerPrefab;

    private LevelData currentLevel;
    private RollerController roller;

    void Start()
    {
        LoadLevel(LevelLibrary.GetTestLevel());
    }

    private void LoadLevel(LevelData levelData)
    {
        currentLevel = levelData;

        gridManager.GenerateGrid(currentLevel);

        SpawnRoller(currentLevel.startPosition);

        gridManager.PaintCell(currentLevel.startPosition);

        Debug.Log($"Loaded level: {currentLevel.levelName}");
        Debug.Log($"Roller start position: {roller.CurrentGridPosition}");
    }

    private void SpawnRoller(Vector2Int startPosition)
    {
        Vector3 startWorldPosition = gridManager.GetCellWorldPosition(startPosition);

        if (roller != null)
        {
            Destroy(roller.gameObject);
        }

        roller = Instantiate(rollerPrefab);
        roller.Initialize(startPosition, startWorldPosition);
    }
}
