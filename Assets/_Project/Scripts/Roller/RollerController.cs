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
}