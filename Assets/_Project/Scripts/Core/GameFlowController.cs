using UnityEngine;
using System.Collections.Generic;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] private UIController uiController;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        uiController.PlayClicked += HandlePlayClicked;
        uiController.LevelsClicked += HandleLevelsClicked;
        uiController.BackToMenuClicked += HandleBackToMenuClicked;
        uiController.LevelSelected += HandleLevelSelected;
    }

    private void OnDisable()
    {
        uiController.PlayClicked -= HandlePlayClicked;
        uiController.LevelsClicked -= HandleLevelsClicked;
        uiController.BackToMenuClicked -= HandleBackToMenuClicked;
        uiController.LevelSelected -= HandleLevelSelected;
    }

    private void HandlePlayClicked()
    {
        int levelIndex = GetLevelToPlay();

        gameManager.LoadLevel(levelIndex);
        uiController.ShowScreen(UIScreen.Gameplay);

        Debug.Log($"GameFlowController: Starting level {levelIndex}");
    }

    private void HandleLevelsClicked()
    {
        List<LevelChapterData> chapters = LevelLibrary.GetLevelChapters();
        uiController.DisplayLevelChapters(chapters);
        uiController.ShowScreen(UIScreen.LevelSelect);
    }

    private void HandleBackToMenuClicked()
    {
        uiController.ShowScreen(UIScreen.MainMenu);
    }

    private void HandleLevelSelected(int levelIndex)
    {
        gameManager.LoadLevel(levelIndex);
        uiController.ShowScreen(UIScreen.Gameplay);
    }

    private int GetLevelToPlay()
    {
        return 0;
    }
}
