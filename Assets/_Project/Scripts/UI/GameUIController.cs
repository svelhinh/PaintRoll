using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UIElements;

public class GameUIController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    [Header("Victory Feedback")]
    [SerializeField] private float victoryPopStartScale = 0.9f;
    [SerializeField] private float victoryPopDuration = 0.12f;

    private Coroutine victoryFeedbackCoroutine;

    public event Action NextLevelClicked;
    public event Action RestartClicked;
    public event Action PlayAgainClicked;

    private Label progressLabel;
    private VisualElement victoryPanel;
    private Button restartButton;
    private Button nextLevelButton;
    private Button playAgainButton;

    private LevelProgressController levelProgressController;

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

        progressLabel = root.Q<Label>("ProgressLabel");
        victoryPanel = root.Q<VisualElement>("VictoryPanel");
        restartButton = root.Q<Button>("RestartButton");
        nextLevelButton = root.Q<Button>("NextLevelButton");
        playAgainButton = root.Q<Button>("PlayAgainButton");

        if (restartButton != null)
        {
            restartButton.clicked += HandleRestartClicked;
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.clicked += HandleNextLevelClicked;
        }

        if (playAgainButton != null)
        {
            playAgainButton.clicked += HandlePlayAgainClicked;
        }

        HideLevelComplete();
    }

    public void Initialize(LevelProgressController progressController)
    {
        levelProgressController = progressController;
        HideLevelComplete();

        Label levelCompleteLabel = victoryPanel?.Q<Label>("LevelCompleteLabel");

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
        Debug.Log("Play again button clicked in UI.");
        PlayAgainClicked?.Invoke();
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
        if (victoryPanel != null)
        {
            victoryPanel.style.display = DisplayStyle.Flex;

            PlayVictoryFeedback();
        }
    }

    public void HideLevelComplete()
    {
        if (victoryPanel != null)
        {
            victoryPanel.style.display = DisplayStyle.None;
            victoryPanel.transform.scale = Vector3.one;
        }
    }

    private void OnDestroy()
    {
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
    }

    public void ShowAllLevelsComplete()
    {
        if (victoryPanel != null)
        {
            victoryPanel.style.display = DisplayStyle.Flex;

            PlayVictoryFeedback();
        }

        Label levelCompleteLabel = victoryPanel?.Q<Label>("LevelCompleteLabel");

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
        if (victoryPanel == null)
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

        victoryPanel.transform.scale = startScale;

        float elapsedTime = 0f;

        while (elapsedTime < victoryPopDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / victoryPopDuration);
            victoryPanel.transform.scale = Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        victoryPanel.transform.scale = targetScale;
        victoryFeedbackCoroutine = null;
    }
}