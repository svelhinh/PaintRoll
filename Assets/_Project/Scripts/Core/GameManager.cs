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

    [Header("Prefabs")]
    [SerializeField] private RollerController rollerPrefab;

    private LevelData currentLevel;
    private RollerController roller;
    private bool isLevelComplete;
    private GUIStyle levelCompleteStyle;
    private GUIStyle nextLevelButtonStyle;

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
    }

    void Start()
    {
        LoadLevel(LevelLibrary.GetTestLevel());
    }

    private void LoadLevel(LevelData levelData)
    {
        currentLevel = levelData;
        isLevelComplete = false;

        levelProgressController.Initialize(currentLevel);

        gridManager.GenerateGrid(currentLevel);

        SpawnRoller(currentLevel.StartPosition);

        rollerMovementController.Initialize(roller, gridManager);
        paintingController.Initialize(gridManager);

        bool startCellWasPainted = paintingController.PaintCell(currentLevel.StartPosition);
        levelProgressController.AddPaintedCells(startCellWasPainted ? 1 : 0);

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

        Debug.Log("Level Complete");
    }

    private void OnGUI()
    {
        if (!isLevelComplete)
        {
            return;
        }

        if (levelCompleteStyle == null)
        {
            levelCompleteStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 72,
                alignment = TextAnchor.MiddleCenter,
                normal =
            {
                textColor = Color.white
            }
            };
        }

        GUI.Label(new Rect(0, Screen.height / 2f - 80f, Screen.width, 160f), "Level Complete", levelCompleteStyle);

        if (nextLevelButtonStyle == null)
        {
            nextLevelButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 48,
                alignment = TextAnchor.MiddleCenter
            };
        }

        if (GUI.Button(
        new Rect(Screen.width / 2f - 250f, Screen.height / 2f + 100f, 500f, 120f),
        "Next Level",
        nextLevelButtonStyle
    ))
        {
            Debug.Log("Next Level button clicked.");
        }
    }
}
