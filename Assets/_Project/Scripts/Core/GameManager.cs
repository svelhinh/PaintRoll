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
    [SerializeField] private UIController uiController;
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

        if (uiController == null)
        {
            uiController = GetComponent<UIController>();
        }

        if (levelCameraController == null)
        {
            levelCameraController = FindAnyObjectByType<LevelCameraController>();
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

        if (uiController != null)
        {
            uiController.NextLevelClicked += HandleNextLevelClicked;
            uiController.RestartClicked += HandleRestartClicked;
            uiController.PlayAgainClicked += HandlePlayAgainClicked;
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

        if (uiController != null)
        {
            uiController.NextLevelClicked -= HandleNextLevelClicked;
            uiController.RestartClicked -= HandleRestartClicked;
            uiController.PlayAgainClicked -= HandlePlayAgainClicked;
        }
    }

    void Start()
    {
        levels = LevelLibrary.GetGameLevels();
        currentLevelIndex = 0;
    }

    public void LoadLevel(int levelIndex)
    {
        if (levels == null)
        {
            levels = LevelLibrary.GetGameLevels();
        }

        if (levelIndex < 0 || levelIndex >= levels.Count)
        {
            Debug.LogWarning($"Cannot load level: index {levelIndex} is out of range.");
            return;
        }

        currentLevelIndex = levelIndex;
        LoadLevel(levels[currentLevelIndex]);
    }

    private void LoadLevel(LevelData levelData)
    {
        currentLevel = levelData;
        isLevelComplete = false;

        levelProgressController.Initialize(currentLevel);
        uiController.Initialize(levelProgressController);

        gridManager.GenerateGrid(currentLevel);

        if (levelCameraController != null)
        {
            levelCameraController.FrameLevel(levelData);
        }
        else
        {
            Debug.LogWarning("Cannot frame level: level camera controller is missing.");
        }

        SpawnRoller(currentLevel.StartPosition);

        rollerMovementController.Initialize(roller, gridManager);
        paintingController.Initialize(gridManager);

        bool startCellWasPainted = paintingController.PaintCell(currentLevel.StartPosition, false);
        levelProgressController.AddPaintedCells(startCellWasPainted ? 1 : 0);

        uiController.UpdateProgress();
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
            if (roller != null)
            {
                roller.PlayInvalidMoveFeedback(direction);
            }

            return;
        }

        StartCoroutine(HandleMovementAnimation(movementResult));
    }

    private void CompleteLevel()
    {
        if (isLevelComplete)
        {
            return;
        }

        isLevelComplete = true;

        uiController.ShowLevelComplete();
    }

    private void HandleNextLevelClicked()
    {
        int nextLevelIndex = currentLevelIndex + 1;

        if (nextLevelIndex >= levels.Count)
        {
            uiController.ShowAllLevelsComplete();
            return;
        }

        currentLevelIndex = nextLevelIndex;
        LoadLevel(levels[currentLevelIndex]);
        uiController.ShowScreen(UIScreen.Gameplay);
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

        LoadLevel(currentLevel);
        uiController.ShowScreen(UIScreen.Gameplay);
    }

    private void HandlePlayAgainClicked()
    {
        currentLevelIndex = 0;
        LoadLevel(levels[currentLevelIndex]);
        uiController.ShowScreen(UIScreen.Gameplay);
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
        uiController.UpdateProgress();
    }
}
