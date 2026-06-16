using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeInputController : MonoBehaviour
{
    public event Action<Vector2Int> DirectionPressed;

    [Header("Settings")]
    [SerializeField] private float minimumSwipeDistance = 80f;

    private Vector2 swipeStartPosition;
    private bool isTrackingSwipe;

    private void Update()
    {
        DetectSwipeStart();
        DetectSwipeEnd();
    }

    private void DetectSwipeStart()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null)
        {
            return;
        }

        if (touchscreen.primaryTouch.press.wasPressedThisFrame)
        {
            swipeStartPosition = touchscreen.primaryTouch.position.ReadValue();
            isTrackingSwipe = true;

            Debug.Log($"Swipe start: {swipeStartPosition}");
        }
    }

    private void DetectSwipeEnd()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null || !isTrackingSwipe)
        {
            return;
        }

        if (touchscreen.primaryTouch.press.wasReleasedThisFrame)
        {
            Vector2 swipeEndPosition = touchscreen.primaryTouch.position.ReadValue();
            isTrackingSwipe = false;

            Vector2 swipeDelta = swipeEndPosition - swipeStartPosition;

            if (swipeDelta.magnitude < minimumSwipeDistance)
            {
                Debug.Log("Swipe ignored: too short.");
                return;
            }

            Vector2Int direction = GetDominantDirection(swipeDelta);
            DirectionPressed?.Invoke(direction);
        }
    }

    private Vector2Int GetDominantDirection(Vector2 swipeDelta)
    {
        if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
        {
            return swipeDelta.x > 0
                ? Vector2Int.right
                : Vector2Int.left;
        }

        return swipeDelta.y > 0
            ? Vector2Int.up
            : Vector2Int.down;
    }
}