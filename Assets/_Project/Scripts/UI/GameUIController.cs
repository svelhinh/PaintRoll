using UnityEngine;
using System;

public class GameUIController : MonoBehaviour
{
    [SerializeField] private bool logProgress = true;

    public event Action NextLevelClicked;

    private LevelProgressController levelProgressController;
    private GUIStyle progressLabelStyle;
    private bool isLevelComplete;
    private GUIStyle levelCompleteStyle;
    private GUIStyle nextLevelButtonStyle;

    public void Initialize(LevelProgressController progressController)
    {
        levelProgressController = progressController;
        isLevelComplete = false;
    }

    private void OnGUI()
    {
        DrawProgressDebug();
        DrawLevelComplete();
        DrawNextLevelButton();
    }

    private void DrawProgressDebug()
    {
        if (!logProgress || levelProgressController == null)
        {
            return;
        }

        if (progressLabelStyle == null)
        {
            progressLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 64,
                normal =
                {
                    textColor = Color.white
                }
            };
        }

        GUI.Label(
            new Rect(40, 40, 800, 120),
            $"Painted: {levelProgressController.PaintedCellsCount} / {levelProgressController.PaintableCellsCount}",
            progressLabelStyle
        );
    }

    private void DrawLevelComplete()
    {
        if (!isLevelComplete)
        {
            return;
        }

        if (levelCompleteStyle == null)
        {
            levelCompleteStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 72,
                alignment = TextAnchor.MiddleCenter,
                normal =
            {
                textColor = Color.white
            }
            };
        }

        GUI.Label(
            new Rect(0, Screen.height / 2f - 80f, Screen.width, 160f),
            "Level Complete",
            levelCompleteStyle
        );
    }

    private void DrawNextLevelButton()
    {
        if (!isLevelComplete)
        {
            return;
        }

        if (nextLevelButtonStyle == null)
        {
            nextLevelButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 48,
                alignment = TextAnchor.MiddleCenter
            };
        }

        if (GUI.Button(
                new Rect(Screen.width / 2f - 250f, Screen.height / 2f + 100f, 500f, 120f),
                "Next Level",
                nextLevelButtonStyle
            ))
        {
            NextLevelClicked?.Invoke();
        }
    }

    public void ShowLevelComplete()
    {
        isLevelComplete = true;
    }
}