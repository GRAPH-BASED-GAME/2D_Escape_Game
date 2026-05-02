using UnityEngine;
using System;
using System.Collections.Generic;

public static class ExamManager 
{
    public static event Action<bool, int> OnExamFinished;

    [Serializable]
    public class AnswerResult
    {
        public string questionText;
        public string selectedAnswer;
        public string correctAnswer;
        public string feedbackText;
        public bool isCorrect;
    }

    public static int currentScore = 0;
    public static int questionsAnswered = 0;
    private static bool isFakeExam = false;
    private static readonly List<AnswerResult> answerHistory = new List<AnswerResult>();

    public static IReadOnlyList<AnswerResult> AnswerHistory => answerHistory;
    public static bool IsFakeExam => isFakeExam;

    public static void StartExam(bool fake) 
    {
        isFakeExam = fake;
        currentScore = 0;
        questionsAnswered = 0;
        answerHistory.Clear();
        Debug.Log(fake ? "--- SAHTE SINAV BAŞLADI ---" : "--- GERÇEK SINAV BAŞLADI ---");
    }

    public static void SubmitAnswer(bool isCorrect, string feedback) 
    {
        SubmitAnswerDetailed(
            "",
            isCorrect ? "Dogru" : "Yanlis",
            isCorrect ? "Dogru" : "Dogru cevap",
            feedback,
            isCorrect);
    }

    public static void SubmitAnswer(ExamQuestion question, int selectedOptionIndex)
    {
        if (question == null)
        {
            SubmitAnswer(false, "Soru verisi bulunamadi.");
            return;
        }

        int clampedSelected = Mathf.Clamp(selectedOptionIndex, -1, question.options != null ? question.options.Length - 1 : -1);
        int clampedCorrect = Mathf.Clamp(question.correctOptionIndex, 0, question.options != null ? question.options.Length - 1 : 0);

        string selected = (question.options != null && clampedSelected >= 0) ? question.options[clampedSelected] : "Secim yok";
        string correct = (question.options != null && question.options.Length > 0) ? question.options[clampedCorrect] : "";
        bool isCorrect = clampedSelected == question.correctOptionIndex;

        SubmitAnswerDetailed(question.questionText, selected, correct, question.feedbackText, isCorrect);
    }

    public static void SubmitAnswerDetailed(string questionText, string selectedAnswer, string correctAnswer, string feedback, bool isCorrect)
    {
        questionsAnswered++;

        answerHistory.Add(new AnswerResult
        {
            questionText = questionText ?? string.Empty,
            selectedAnswer = selectedAnswer ?? string.Empty,
            correctAnswer = correctAnswer ?? string.Empty,
            feedbackText = feedback ?? string.Empty,
            isCorrect = isCorrect
        });
        
        if (isCorrect) {
            currentScore += 50; 
            Debug.Log("DOĞRU! Puan eklendi. Toplam Puan: " + currentScore);
        } else {
            Debug.Log("YANLIŞ! Eğitici Bilgi: " + feedback);
        }

        if (questionsAnswered >= 2) {
            FinishExam();
        }
    }

    private static void FinishExam() 
    {
        bool hasListeners = OnExamFinished != null;
        OnExamFinished?.Invoke(isFakeExam, currentScore);

        if (isFakeExam) {
            Debug.Log("Sahte Sınav Bitti. Gözler kapanıyor... 2. Rüyaya Geçiş!");
            if (!hasListeners) {
                GameManager.Instance.UpdateState(GameManager.GameState.Dream2_LivingRoom);
            }
        } else {
            Debug.Log("GERÇEK SINAV BİTTİ! Toplam Puan: " + currentScore);
            if (!hasListeners) {
                GameManager.Instance.UpdateState(GameManager.GameState.GameEnd);
            }
        }
    }
}