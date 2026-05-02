using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PostExamUIController : MonoBehaviour
{
    [Header("Main Containers")]
    [SerializeField] private GameObject rootPanel;

    [Header("Summary Text")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text answersText;

    [Header("Result Panels")]
    [SerializeField] private GameObject score0Panel;
    [SerializeField] private GameObject score50Panel;
    [SerializeField] private GameObject score100Panel;

    [Header("Restart Buttons")]
    [SerializeField] private Button restartFromScore0Button;
    [SerializeField] private Button restartFromScore50Button;
    [SerializeField] private Button restartFromScore100Button;

    [Header("Flow Buttons")]
    [SerializeField] private Button continueAfterFakeExamButton;

    private void OnEnable()
    {
        ExamManager.OnExamFinished += HandleExamFinished;

        BindRestartButton(restartFromScore0Button);
        BindRestartButton(restartFromScore50Button);
        BindRestartButton(restartFromScore100Button);

        if (continueAfterFakeExamButton != null)
        {
            continueAfterFakeExamButton.onClick.RemoveListener(HandleContinueAfterFakeExam);
            continueAfterFakeExamButton.onClick.AddListener(HandleContinueAfterFakeExam);
        }

        SetVisible(false);
    }

    private void OnDisable()
    {
        ExamManager.OnExamFinished -= HandleExamFinished;
    }

    private void HandleExamFinished(bool isFakeExam, int score)
    {
        if (!isFakeExam && GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.GameEnd)
        {
            GameManager.Instance.UpdateState(GameManager.GameState.GameEnd);
        }

        SetVisible(true);

        if (titleText != null)
        {
            titleText.text = isFakeExam ? "Rüya Sınav Sonucu" : "Gerçek Sınav Sonucu";
        }

        if (scoreText != null)
        {
            scoreText.text = "Puan: " + score + "/100";
        }

        RenderAnswerSummary();
        ToggleResultPanels(score, isFakeExam);
    }

    private void RenderAnswerSummary()
    {
        if (answersText == null)
        {
            return;
        }

        var history = ExamManager.AnswerHistory;
        var sb = new StringBuilder();

        for (int i = 0; i < history.Count; i++)
        {
            ExamManager.AnswerResult result = history[i];
            sb.AppendLine((i + 1) + ". Soru: " + result.questionText);
            sb.AppendLine("Senin cevabin: " + result.selectedAnswer);
            sb.AppendLine("Dogru cevap: " + result.correctAnswer);
            sb.AppendLine("Ipucu/Cozum: " + result.feedbackText);
            sb.AppendLine(result.isCorrect ? "Durum: Dogru" : "Durum: Yanlis");
            sb.AppendLine();
        }

        if (history.Count == 0)
        {
            sb.AppendLine("Cevap kaydi bulunamadi.");
        }

        answersText.text = sb.ToString();
    }

    private void ToggleResultPanels(int score, bool isFakeExam)
    {
        SetActive(score0Panel, score == 0);
        SetActive(score50Panel, score == 50);
        SetActive(score100Panel, score == 100);

        if (continueAfterFakeExamButton != null)
        {
            continueAfterFakeExamButton.gameObject.SetActive(isFakeExam);
        }
    }

    private void HandleContinueAfterFakeExam()
    {
        SetVisible(false);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.NotifyPostExamScreenReady();
        }
    }

    private void BindRestartButton(Button button)
    {
        if (button == null)
        {
            return;
        }

        button.onClick.RemoveListener(HandleRestart);
        button.onClick.AddListener(HandleRestart);
    }

    private void HandleRestart()
    {
        SetVisible(false);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    private void SetVisible(bool visible)
    {
        SetActive(rootPanel, visible);
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null)
        {
            target.SetActive(active);
        }
    }
}
