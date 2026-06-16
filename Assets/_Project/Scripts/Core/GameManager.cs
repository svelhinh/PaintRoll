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
        MovementResult movementResult = rollerMovementController.TryMove(direction);

        if (movementResult == null || !movementResult.CanMove)
        {
            return;
        }

        int newlyPaintedCellsCount = paintingController.PaintMovementPath(movementResult);

        levelProgressController.AddPaintedCells(newlyPaintedCellsCount);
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
}
