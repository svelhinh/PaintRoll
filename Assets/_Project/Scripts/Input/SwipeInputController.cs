using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeInputController : MonoBehaviour
{
    public event Action<Vector2Int> DirectionPressed;

    [Header("Settings")]
    [SerializeField] private float minimumSwipeDistance = 80f;
    [SerializeField] private float maximumDirectionAngle = 25f;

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

            if (!TryGetDominantDirection(swipeDelta, out Vector2Int direction))
            {
                Debug.Log("Swipe ignored: too diagonal.");
                return;
            }

            DirectionPressed?.Invoke(direction);
        }
    }

    private bool TryGetDominantDirection(Vector2 swipeDelta, out Vector2Int direction)
    {
        direction = Vector2Int.zero;

        Vector2 swipeDirection = swipeDelta.normalized;

        if (Vector2.Angle(swipeDirection, Vector2.up) <= maximumDirectionAngle)
        {
            direction = Vector2Int.up;
            return true;
        }

        if (Vector2.Angle(swipeDirection, Vector2.down) <= maximumDirectionAngle)
        {
            direction = Vector2Int.down;
            return true;
        }

        if (Vector2.Angle(swipeDirection, Vector2.right) <= maximumDirectionAngle)
        {
            direction = Vector2Int.right;
            return true;
        }

        if (Vector2.Angle(swipeDirection, Vector2.left) <= maximumDirectionAngle)
        {
            direction = Vector2Int.left;
            return true;
        }

        return false;
    }
}