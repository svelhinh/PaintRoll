using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInputController : MonoBehaviour
{
    public event Action<Vector2Int> DirectionPressed;

    private void Update()
    {
        if (TryGetKeyboardDirection(out Vector2Int direction))
        {
            DirectionPressed?.Invoke(direction);
        }
    }

    private bool TryGetKeyboardDirection(out Vector2Int direction)
    {
        direction = Vector2Int.zero;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return false;
        }

        if (keyboard.upArrowKey.wasPressedThisFrame ||
            keyboard.zKey.wasPressedThisFrame ||
            keyboard.wKey.wasPressedThisFrame)
        {
            direction = Vector2Int.up;
            return true;
        }

        if (keyboard.downArrowKey.wasPressedThisFrame ||
            keyboard.sKey.wasPressedThisFrame)
        {
            direction = Vector2Int.down;
            return true;
        }

        if (keyboard.leftArrowKey.wasPressedThisFrame ||
            keyboard.qKey.wasPressedThisFrame ||
            keyboard.aKey.wasPressedThisFrame)
        {
            direction = Vector2Int.left;
            return true;
        }

        if (keyboard.rightArrowKey.wasPressedThisFrame ||
            keyboard.dKey.wasPressedThisFrame)
        {
            direction = Vector2Int.right;
            return true;
        }

        return false;
    }
}