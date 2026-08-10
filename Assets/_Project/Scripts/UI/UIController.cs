using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;

public enum UIScreen
{
    MainMenu,
    LevelSelect,
    Gameplay,
    LevelComplete
}

public class UIController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    [Header("Victory Feedback")]
    [SerializeField] private float victoryPopStartScale = 0.9f;
    [SerializeField] private float victoryPopDuration = 0.12f;

    private Coroutine victoryFeedbackCoroutine;

    public event Action PlayClicked;
    public event Action LevelsClicked;
    public event Action NextLevelClicked;
    public event Action RestartClicked;
    public event Action PlayAgainClicked;
    public event Action BackToMenuClicked;
    public event Action<int> LevelSelected;

    private Button playButton;
    private Button levelsButton;
    private Label progressLabel;
    private Button restartButton;
    private Button nextLevelButton;
    private Button playAgainButton;
    private Button levelSelectBackButton;
    private Button gameplayBackButton;

    private LevelProgressController levelProgressController;

    private VisualElement mainMenuScreen;
    private VisualElement levelSelectScreen;
    private VisualElement gameplayHUD;
    private VisualElement levelCompleteScreen;
    private VisualElement levelChaptersContainer;

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        BindUIElements();
    }

    private void BindUIElements()
    {
        if (uiDocument == null)
        {
            Debug.LogWarning("Cannot bind UI: UIDocument is missing.");
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        BindScreens(root);
        BindMainMenu();
        BindLevelSelect();
        BindGameplayHUD();
        BindLevelComplete();

        ShowScreen(UIScreen.MainMenu);
    }

    private void BindScreens(VisualElement root)
    {
        mainMenuScreen = root.Q<VisualElement>("MainMenuScreen");
        levelSelectScreen = root.Q<VisualElement>("LevelSelectScreen");
        gameplayHUD = root.Q<VisualElement>("GameplayHUD");
        levelCompleteScreen = root.Q<VisualElement>("LevelCompleteScreen");
    }

    private void BindMainMenu()
    {
        playButton = mainMenuScreen.Q<Button>("PlayButton");
        levelsButton = mainMenuScreen.Q<Button>("LevelsButton");

        if (playButton != null)
        {
            playButton.clicked += HandlePlayClicked;
        }

        if (levelsButton != null)
        {
            levelsButton.clicked += HandleLevelsClicked;
        }
    }

    private void BindLevelSelect()
    {
        levelChaptersContainer = levelSelectScreen.Q<VisualElement>("LevelChaptersContainer");
        levelSelectBackButton = levelSelectScreen.Q<Button>("BackToMenuButton");

        if (levelChaptersContainer == null)
        {
            Debug.LogWarning("Cannot bind level select: LevelChaptersContainer is missing.");
        }

        if (levelSelectBackButton != null)
        {
            levelSelectBackButton.clicked += HandleBackToMenuClicked;
        }
    }

    private void BindGameplayHUD()
    {
        progressLabel = gameplayHUD.Q<Label>("ProgressLabel");
        restartButton = gameplayHUD.Q<Button>("RestartButton");
        gameplayBackButton = gameplayHUD.Q<Button>("BackToMenuButton");

        if (restartButton != null)
        {
            restartButton.clicked += HandleRestartClicked;
        }

        if (gameplayBackButton != null)
        {
            gameplayBackButton.clicked += HandleBackToMenuClicked;
        }
    }

    private void BindLevelComplete()
    {
        nextLevelButton = levelCompleteScreen.Q<Button>("NextLevelButton");
        playAgainButton = levelCompleteScreen.Q<Button>("PlayAgainButton");

        if (nextLevelButton != null)
        {
            nextLevelButton.clicked += HandleNextLevelClicked;
        }

        if (playAgainButton != null)
        {
            playAgainButton.clicked += HandlePlayAgainClicked;
        }
    }

    public void Initialize(LevelProgressController progressController)
    {
        levelProgressController = progressController;

        Label levelCompleteLabel = levelCompleteScreen?.Q<Label>("LevelCompleteLabel");

        if (levelCompleteLabel != null)
        {
            levelCompleteLabel.text = "Level Complete";
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.style.display = DisplayStyle.Flex;
        }

        if (playAgainButton != null)
        {
            playAgainButton.style.display = DisplayStyle.None;
        }

        UpdateProgress();
    }

    public void ShowScreen(UIScreen screen)
    {
        mainMenuScreen.style.display = screen == UIScreen.MainMenu
            ? DisplayStyle.Flex
            : DisplayStyle.None;

        levelSelectScreen.style.display = screen == UIScreen.LevelSelect
            ? DisplayStyle.Flex
            : DisplayStyle.None;

        gameplayHUD.style.display = screen == UIScreen.Gameplay
            ? DisplayStyle.Flex
            : DisplayStyle.None;

        levelCompleteScreen.style.display = screen == UIScreen.LevelComplete
            ? DisplayStyle.Flex
            : DisplayStyle.None;
    }

    private void HandlePlayClicked()
    {
        PlayClicked?.Invoke();
    }

    private void HandleLevelsClicked()
    {
        LevelsClicked?.Invoke();
    }

    private void HandleRestartClicked()
    {
        RestartClicked?.Invoke();
    }

    private void HandleNextLevelClicked()
    {
        NextLevelClicked?.Invoke();
    }

    private void HandlePlayAgainClicked()
    {
        PlayAgainClicked?.Invoke();
    }

    private void HandleBackToMenuClicked()
    {
        BackToMenuClicked?.Invoke();
    }

    private void HandleLevelSelected(int levelIndex)
    {
        LevelSelected?.Invoke(levelIndex);
    }

    public void UpdateProgress()
    {
        if (progressLabel == null || levelProgressController == null)
        {
            return;
        }

        progressLabel.text =
            $"Painted: {levelProgressController.PaintedCellsCount} / {levelProgressController.PaintableCellsCount}";
    }

    public void ShowLevelComplete()
    {
        ShowScreen(UIScreen.LevelComplete);

        PlayVictoryFeedback();
    }

    private void OnDestroy()
    {
        if (playButton != null)
        {
            playButton.clicked -= HandlePlayClicked;
        }

        if (levelsButton != null)
        {
            levelsButton.clicked -= HandleLevelsClicked;
        }

        if (restartButton != null)
        {
            restartButton.clicked -= HandleRestartClicked;
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.clicked -= HandleNextLevelClicked;
        }

        if (playAgainButton != null)
        {
            playAgainButton.clicked -= HandlePlayAgainClicked;
        }

        if (levelSelectBackButton != null)
        {
            levelSelectBackButton.clicked -= HandleBackToMenuClicked;
        }

        if (gameplayBackButton != null)
        {
            gameplayBackButton.clicked -= HandleBackToMenuClicked;
        }
    }

    public void ShowAllLevelsComplete()
    {
        ShowScreen(UIScreen.LevelComplete);

        PlayVictoryFeedback();

        Label levelCompleteLabel = levelCompleteScreen?.Q<Label>("LevelCompleteLabel");

        if (levelCompleteLabel != null)
        {
            levelCompleteLabel.text = "All levels complete";
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.style.display = DisplayStyle.None;
        }

        if (playAgainButton != null)
        {
            playAgainButton.style.display = DisplayStyle.Flex;
        }
    }

    private void PlayVictoryFeedback()
    {
        if (levelCompleteScreen == null)
        {
            return;
        }

        if (victoryFeedbackCoroutine != null)
        {
            StopCoroutine(victoryFeedbackCoroutine);
        }

        victoryFeedbackCoroutine = StartCoroutine(PlayVictoryFeedbackCoroutine());
    }

    private IEnumerator PlayVictoryFeedbackCoroutine()
    {
        Vector3 startScale = Vector3.one * victoryPopStartScale;
        Vector3 targetScale = Vector3.one;

        levelCompleteScreen.style.scale = new Scale(startScale);

        float elapsedTime = 0f;

        while (elapsedTime < victoryPopDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / victoryPopDuration);
            Vector3 currentScale = Vector3.Lerp(startScale, targetScale, t);

            levelCompleteScreen.style.scale = new Scale(currentScale);

            yield return null;
        }

        levelCompleteScreen.style.scale = new Scale(targetScale);
        victoryFeedbackCoroutine = null;
    }

    public void DisplayLevelChapters(List<LevelChapterData> chapters)
    {
        if (levelChaptersContainer == null)
        {
            Debug.LogWarning("Cannot display level chapters: LevelChaptersContainer is missing.");
            return;
        }

        levelChaptersContainer.Clear();

        foreach (LevelChapterData chapter in chapters)
        {
            VisualElement chapterSection = new VisualElement();
            chapterSection.AddToClassList("chapter-section");

            Label chapterTitle = new Label(chapter.Title);
            chapterTitle.AddToClassList("chapter-title");
            chapterSection.Add(chapterTitle);

            VisualElement levelGrid = new VisualElement();
            levelGrid.AddToClassList("level-grid");

            foreach (int levelIndex in chapter.LevelIndices)
            {
                Button levelButton = new Button();
                levelButton.text = (levelIndex + 1).ToString();
                levelButton.AddToClassList("level-button");

                LevelState state = GetTemporaryLevelState(levelIndex);
                levelButton.AddToClassList(GetLevelStateClass(state));

                levelGrid.Add(levelButton);

                if (state != LevelState.Locked)
                {
                    levelButton.clicked += () => HandleLevelSelected(levelIndex);
                }
            }

            chapterSection.Add(levelGrid);
            levelChaptersContainer.Add(chapterSection);
        }
    }

    private string GetLevelStateClass(LevelState state)
    {
        switch (state)
        {
            case LevelState.Locked:
                return "level-button-locked";

            case LevelState.Available:
                return "level-button-available";

            case LevelState.Completed:
                return "level-button-completed";

            default:
                return "level-button-locked";
        }
    }

    private LevelState GetTemporaryLevelState(int levelIndex)
    {
        if (levelIndex == 0)
        {
            return LevelState.Completed;
        }

        if (levelIndex == 1)
        {
            return LevelState.Available;
        }

        return LevelState.Locked;
    }
}