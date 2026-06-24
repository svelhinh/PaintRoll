using System.Collections;
using UnityEngine;

public class GridCell : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Color emptyColor = new Color(0.85f, 0.85f, 0.85f);
    [SerializeField] private Color obstacleColor = new Color(0.15f, 0.15f, 0.15f);
    [SerializeField] private Color paintedColor = new Color(0.9f, 0.1f, 0.25f);

    [Header("Paint Feedback")]
    [SerializeField] private float paintPopScale = 1.08f;
    [SerializeField] private float paintPopDuration = 0.08f;

    private Vector3 baseScale;
    private Coroutine paintFeedbackCoroutine;

    public Vector2Int GridPosition { get; private set; }
    public bool IsObstacle { get; private set; }
    public bool IsPainted { get; private set; }

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        baseScale = transform.localScale;
    }

    public void Initialize(Vector2Int gridPosition, bool isObstacle)
    {
        GridPosition = gridPosition;
        IsObstacle = isObstacle;
        IsPainted = false;

        UpdateVisual();
    }

    public bool Paint(bool playFeedback = true)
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
        if (playFeedback)
        {
            PlayPaintFeedback();
        }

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

    private void PlayPaintFeedback()
    {
        if (paintFeedbackCoroutine != null)
        {
            StopCoroutine(paintFeedbackCoroutine);
        }

        paintFeedbackCoroutine = StartCoroutine(PlayPaintFeedbackCoroutine());
    }

    private IEnumerator PlayPaintFeedbackCoroutine()
    {
        Vector3 targetScale = baseScale * paintPopScale;

        float elapsedTime = 0f;

        while (elapsedTime < paintPopDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / paintPopDuration);
            transform.localScale = Vector3.Lerp(baseScale, targetScale, t);

            yield return null;
        }

        elapsedTime = 0f;

        while (elapsedTime < paintPopDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / paintPopDuration);
            transform.localScale = Vector3.Lerp(targetScale, baseScale, t);

            yield return null;
        }

        transform.localScale = baseScale;
        paintFeedbackCoroutine = null;
    }
}
