using UnityEngine;

[RequireComponent(typeof(Camera))]
public class LevelCameraController : MonoBehaviour
{
    [Header("Framing")]
    [SerializeField] private float cameraPadding = 0.75f;
    [SerializeField] private float cellWorldSize = 1f;
    [SerializeField] private float minimumOrthographicSize = 4f;
    [SerializeField] private Vector2 cameraOffset = Vector2.zero;

    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
    }

    public void FrameLevel(LevelData levelData)
    {
        if (levelData == null)
        {
            Debug.LogWarning("Cannot frame camera: level data is null.");
            return;
        }

        CenterCameraOnGrid();
        UpdateCameraSize(levelData);
    }

    private void CenterCameraOnGrid()
    {
        transform.position = new Vector3(
            cameraOffset.x,
            cameraOffset.y,
            transform.position.z
        );
    }

    private void UpdateCameraSize(LevelData levelData)
    {
        float requiredVerticalSize = (levelData.Height * cellWorldSize * 0.5f) + cameraPadding;
        float requiredHorizontalSize = ((levelData.Width * cellWorldSize * 0.5f) + cameraPadding) / targetCamera.aspect;

        targetCamera.orthographicSize = Mathf.Max(
            minimumOrthographicSize,
            requiredVerticalSize,
            requiredHorizontalSize
        );
    }
}