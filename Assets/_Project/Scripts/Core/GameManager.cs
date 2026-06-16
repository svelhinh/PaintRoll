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

        gridManager.GenerateGrid(currentLevel);

        SpawnRoller(currentLevel.StartPosition);

        rollerMovementController.Initialize(roller, gridManager);
        paintingController.Initialize(gridManager);

        paintingController.PaintCell(currentLevel.StartPosition);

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

        paintingController.PaintMovementPath(movementResult);
    }
}
