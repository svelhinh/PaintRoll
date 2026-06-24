using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RollerController : MonoBehaviour
{
    [SerializeField] private float moveStepDuration = 0.10f;

    [Header("Invalid Move Feedback")]
    [SerializeField] private float invalidMoveDistance = 0.12f;
    [SerializeField] private float invalidMoveDuration = 0.08f;

    public Vector2Int CurrentGridPosition { get; private set; }
    private GridManager gridManager;
    private Coroutine invalidMoveFeedbackCoroutine;

    public void Initialize(Vector2Int startPosition, GridManager gridManager)
    {
        this.gridManager = gridManager;

        MoveTo(startPosition);
    }

    public void MoveTo(Vector2Int gridPosition)
    {
        CurrentGridPosition = gridPosition;

        if (gridManager == null)
        {
            Debug.LogWarning("Cannot move roller: grid manager is missing.");
            return;
        }

        transform.position = gridManager.GetCellWorldPosition(gridPosition);

        gameObject.name = $"Roller_{gridPosition.x}_{gridPosition.y}";
    }

    public IEnumerator MoveAlongPath(IReadOnlyList<Vector2Int> path, Action<Vector2Int> onCellReached)
    {
        foreach (Vector2Int gridPosition in path)
        {
            Vector3 startPosition = transform.position;

            MoveTo(gridPosition);

            Vector3 targetPosition = transform.position;
            transform.position = startPosition;

            float elapsedTime = 0f;

            while (elapsedTime < moveStepDuration)
            {
                elapsedTime += Time.deltaTime;

                float t = Mathf.Clamp01(elapsedTime / moveStepDuration);
                transform.position = Vector3.Lerp(startPosition, targetPosition, t);

                yield return null;
            }

            transform.position = targetPosition;
            CurrentGridPosition = gridPosition;

            onCellReached?.Invoke(gridPosition);
        }
    }

    public void PlayInvalidMoveFeedback(Vector2Int direction)
    {
        if (invalidMoveFeedbackCoroutine != null)
        {
            StopCoroutine(invalidMoveFeedbackCoroutine);
        }

        invalidMoveFeedbackCoroutine = StartCoroutine(PlayInvalidMoveFeedbackCoroutine(direction));
    }

    private IEnumerator PlayInvalidMoveFeedbackCoroutine(Vector2Int direction)
    {
        Vector3 originalPosition = transform.position;

        Vector3 bumpDirection = new Vector3(direction.x, direction.y, 0f).normalized;
        Vector3 bumpPosition = originalPosition + bumpDirection * invalidMoveDistance;

        float halfDuration = invalidMoveDuration * 0.5f;
        float elapsedTime = 0f;

        while (elapsedTime < halfDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / halfDuration);
            transform.position = Vector3.Lerp(originalPosition, bumpPosition, t);

            yield return null;
        }

        elapsedTime = 0f;

        while (elapsedTime < halfDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / halfDuration);
            transform.position = Vector3.Lerp(bumpPosition, originalPosition, t);

            yield return null;
        }

        transform.position = originalPosition;
        invalidMoveFeedbackCoroutine = null;
    }
}