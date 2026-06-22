using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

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
    [SerializeField] private LevelCameraController levelCameraController;

    [Header("Prefabs")]
    [SerializeField] private RollerController rollerPrefab;

    private LevelData currentLevel;
    private RollerController roller;
    private bool isLevelComplete;
    private List<LevelData> levels;
    private int currentLevelIndex;
    private bool isMoving;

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

        levelCameraController.FrameLevel(levelData);

        SpawnRoller(currentLevel.StartPosition);

        rollerMovementController.Initialize(roller, gridManager);
        paintingController.Initialize(gridManager);

        bool startCellWasPainted = paintingController.PaintCell(currentLevel.StartPosition, false);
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

        roller = Instantiate(rollerPrefab);
        roller.Initialize(startPosition, gridManager);
    }

    private void HandleDirectionPressed(Vector2Int direction)
    {
        if (isLevelComplete)
        {
            return;
        }

        if (isMoving)
        {
            return;
        }

        MovementResult movementResult = rollerMovementController.CalculateMovement(direction);

        if (movementResult == null || !movementResult.CanMove)
        {
            Debug.Log("Movement impossible.");

            if (roller != null)
            {
                roller.PlayInvalidMoveFeedback(direction);
            }

            return;
        }

        StartCoroutine(HandleMovementAnimation(movementResult));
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
        if (isMoving)
        {
            return;
        }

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

    private IEnumerator HandleMovementAnimation(MovementResult movementResult)
    {
        isMoving = true;

        yield return roller.MoveAlongPath(movementResult.Path, PaintReachedCell);

        isMoving = false;

        if (levelProgressController.IsLevelComplete)
        {
            CompleteLevel();
        }
    }

    private void PaintReachedCell(Vector2Int gridPosition)
    {
        bool wasPainted = paintingController.PaintCell(gridPosition);

        if (!wasPainted)
        {
            return;
        }

        levelProgressController.AddPaintedCells(1);
        gameUIController.UpdateProgress();
    }
}
