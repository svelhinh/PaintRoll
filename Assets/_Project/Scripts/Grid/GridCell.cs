using UnityEngine;

public class GridCell : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Color emptyColor = new Color(0.85f, 0.85f, 0.85f);
    [SerializeField] private Color obstacleColor = new Color(0.15f, 0.15f, 0.15f);
    [SerializeField] private Color paintedColor = new Color(0.9f, 0.1f, 0.25f);

    public Vector2Int GridPosition { get; private set; }
    public bool IsObstacle { get; private set; }
    public bool IsPainted { get; private set; }

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(Vector2Int gridPosition, bool isObstacle)
    {
        GridPosition = gridPosition;
        IsObstacle = isObstacle;
        IsPainted = false;

        UpdateVisual();
    }

    public bool Paint()
    {
        if (IsObstacle)
        {
            return false;
        }

        if (IsPainted)
        {
            return false;
        }

        IsPainted = true;
        UpdateVisual();

        return true;
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (IsObstacle)
        {
            spriteRenderer.color = obstacleColor;
            return;
        }

        if (IsPainted)
        {
            spriteRenderer.color = paintedColor;
            return;
        }

        spriteRenderer.color = emptyColor;
    }
}
