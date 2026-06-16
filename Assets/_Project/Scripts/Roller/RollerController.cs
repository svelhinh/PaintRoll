using UnityEngine;

public class RollerController : MonoBehaviour
{
    public Vector2Int CurrentGridPosition { get; private set; }

    public void Initialize(Vector2Int startPosition, Vector3 worldPosition)
    {
        CurrentGridPosition = startPosition;
        transform.position = worldPosition;

        gameObject.name = $"Roller_{startPosition.x}_{startPosition.y}";
    }

    public void MoveTo(Vector2Int gridPosition, Vector3 worldPosition)
    {
        CurrentGridPosition = gridPosition;
        transform.position = worldPosition;

        gameObject.name = $"Roller_{gridPosition.x}_{gridPosition.y}";
    }
}