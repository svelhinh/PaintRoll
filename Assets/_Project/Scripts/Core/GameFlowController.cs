using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] private UIController uiController;
    [SerializeField] private GameManager gameManager;

    private void OnEnable()
    {
        uiController.PlayClicked += HandlePlayClicked;
        uiController.LevelsClicked += HandleLevelsClicked;
        uiController.BackToMenuClicked += HandleBackToMenuClicked;
    }

    private void OnDisable()
    {
        uiController.PlayClicked -= HandlePlayClicked;
        uiController.LevelsClicked -= HandleLevelsClicked;
        uiController.BackToMenuClicked -= HandleBackToMenuClicked;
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
        uiController.ShowScreen(UIScreen.LevelSelect);
    }

    private void HandleBackToMenuClicked()
    {
        uiController.ShowScreen(UIScreen.MainMenu);
    }

    private int GetLevelToPlay()
    {
        return 0;
    }
}
