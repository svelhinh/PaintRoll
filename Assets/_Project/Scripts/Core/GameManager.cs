using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private KeyboardInputController keyboardInputController;
    [SerializeField] private RollerMovementController rollerMovementController;
    [SerializeField] private SwipeInputController swipeInputController;
    [SerializeField] private PaintingController paintingController;
    [SerializeField] private LevelProgressController levelProgressController;
    [SerializeField] private GameUIController gameUIController;

    [Header("Prefabs")]
    [SerializeField] private RollerController rollerPrefab;

    [Header("Camera Framing")]
    [SerializeField] private Camera gameCamera;
    [SerializeField] private float cameraPadding = 0.75f;
    [SerializeField] private float cellWorldSize = 1f;
    [SerializeField] private float minimumOrthographicSize = 4f;
    [SerializeField] private Vector2 cameraOffset = Vector2.zero;

    private LevelData currentLevel;
    private RollerController roller;
    private bool isLevelComplete;
    private List<LevelData> levels;
    private int currentLevelIndex;

    private void Awake()
    {
        if (gridManager == null)
        {
            gridManager = GetComponent<GridManager>();
        }

        if (keyboardInputController == null)
        {
            keyboardInputController = GetComponent<KeyboardInputController>();
        }

        if (rollerMovementController == null)
        {
            rollerMovementController = GetComponent<RollerMovementController>();
        }

        if (swipeInputController == null)
        {
            swipeInputController = GetComponent<SwipeInputController>();
        }

        if (paintingController == null)
        {
            paintingController = GetComponent<PaintingController>();
        }

        if (levelProgressController == null)
        {
            levelProgressController = GetComponent<LevelProgressController>();
        }

        if (gameUIController == null)
        {
            gameUIController = GetComponent<GameUIController>();
        }
    }

    private void OnEnable()
    {
        if (keyboardInputController != null)
        {
            keyboardInputController.DirectionPressed += HandleDirectionPressed;
        }

        if (swipeInputController != null)
        {
            swipeInputController.DirectionPressed += HandleDirectionPressed;
        }

        if (gameUIController != null)
        {
            gameUIController.NextLevelClicked += HandleNextLevelClicked;
            gameUIController.RestartClicked += HandleRestartClicked;
            gameUIController.PlayAgainClicked += HandlePlayAgainClicked;
        }
    }

    private void OnDisable()
    {
        if (keyboardInputController != null)
        {
            keyboardInputController.DirectionPressed -= HandleDirectionPressed;
        }

        if (swipeInputController != null)
        {
            swipeInputController.DirectionPressed -= HandleDirectionPressed;
        }

        if (gameUIController != null)
        {
            gameUIController.NextLevelClicked -= HandleNextLevelClicked;
            gameUIController.RestartClicked -= HandleRestartClicked;
            gameUIController.PlayAgainClicked -= HandlePlayAgainClicked;
        }
    }

    void Start()
    {
        levels = LevelLibrary.GetGameLevels();
        currentLevelIndex = 0;

        LoadLevel(levels[currentLevelIndex]);
    }

    private void LoadLevel(LevelData levelData)
    {
        currentLevel = levelData;
        isLevelComplete = false;

        levelProgressController.Initialize(currentLevel);
        gameUIController.Initialize(levelProgressController);

        gridManager.GenerateGrid(currentLevel);

        FrameCameraForLevel(levelData);

        SpawnRoller(currentLevel.StartPosition);

        rollerMovementController.Initialize(roller, gridManager);
        paintingController.Initialize(gridManager);

        bool startCellWasPainted = paintingController.PaintCell(currentLevel.StartPosition);
        levelProgressController.AddPaintedCells(startCellWasPainted ? 1 : 0);

        gameUIController.UpdateProgress();

        Debug.Log($"Level loaded: {currentLevel.Name}");
    }

    private void SpawnRoller(Vector2Int startPosition)
    {
        if (roller != null)
        {
            Destroy(roller.gameObject);
        }

        Vector3 startWorldPosition = gridManager.GetCellWorldPosition(startPosition);

        roller = Instantiate(rollerPrefab);
        roller.Initialize(startPosition, startWorldPosition);
    }

    private void HandleDirectionPressed(Vector2Int direction)
    {
        if (isLevelComplete)
        {
            return;
        }

        MovementResult movementResult = rollerMovementController.TryMove(direction);

        if (movementResult == null || !movementResult.CanMove)
        {
            return;
        }

        int newlyPaintedCellsCount = paintingController.PaintMovementPath(movementResult);
        levelProgressController.AddPaintedCells(newlyPaintedCellsCount);

        gameUIController.UpdateProgress();

        if (levelProgressController.IsLevelComplete)
        {
            CompleteLevel();
        }
    }

    private int CalculatePaintableCellsCount(LevelData levelData)
    {
        int totalCells = levelData.Width * levelData.Height;
        int validObstacleCount = 0;

        foreach (Vector2Int obstaclePosition in levelData.Obstacles)
        {
            bool isInsideGrid =
                obstaclePosition.x >= 0 &&
                obstaclePosition.x < levelData.Width &&
                obstaclePosition.y >= 0 &&
                obstaclePosition.y < levelData.Height;

            if (isInsideGrid)
            {
                validObstacleCount++;
            }
        }

        return totalCells - validObstacleCount;
    }

    private void CompleteLevel()
    {
        if (isLevelComplete)
        {
            return;
        }

        isLevelComplete = true;

        gameUIController.ShowLevelComplete();

        Debug.Log("Level Complete");
    }

    private void HandleNextLevelClicked()
    {
        int nextLevelIndex = currentLevelIndex + 1;

        if (nextLevelIndex >= levels.Count)
        {
            Debug.Log("No more levels.");
            gameUIController.ShowAllLevelsComplete();
            return;
        }

        currentLevelIndex = nextLevelIndex;
        LoadLevel(levels[currentLevelIndex]);
    }

    private void HandleRestartClicked()
    {
        if (currentLevel == null)
        {
            Debug.LogWarning("Cannot restart: no current level loaded.");
            return;
        }

        Debug.Log("Restart level.");

        LoadLevel(currentLevel);
    }

    private void HandlePlayAgainClicked()
    {
        currentLevelIndex = 0;
        LoadLevel(levels[currentLevelIndex]);
    }

    private void FrameCameraForLevel(LevelData levelData)
    {
        if (gameCamera == null)
        {
            gameCamera = Camera.main;
        }

        if (gameCamera == null)
        {
            Debug.LogWarning("No camera found to frame the level.");
            return;
        }

        float gridCenterX = 0f;
        float gridCenterY = 0f;

        gameCamera.transform.position = new Vector3(
            gridCenterX + cameraOffset.x,
            gridCenterY + cameraOffset.y,
            gameCamera.transform.position.z
        );

        float requiredVerticalSize = (levelData.Height * cellWorldSize * 0.5f) + cameraPadding;
        float requiredHorizontalSize = ((levelData.Width * cellWorldSize * 0.5f) + cameraPadding) / gameCamera.aspect;

        gameCamera.orthographicSize = Mathf.Max(
            minimumOrthographicSize,
            requiredVerticalSize,
            requiredHorizontalSize
        );
    }
}
