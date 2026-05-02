using UnityEngine;

[System.Serializable]
public class DialogueData {
    public string characterName;
    public string[] sentences;
}

[System.Serializable]
public class ExamQuestion {
    public string questionText;
    public string[] options;
    public int correctOptionIndex; 
    public string feedbackText;    
}

[System.Serializable]
public class GameJSONData {
    public DialogueData[] dialogues;
    public ExamQuestion[] fakeExamQuestions;
    public ExamQuestion[] realExamQuestions;
}