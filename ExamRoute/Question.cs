public abstract class Question
{
    public string Header { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int Marks { get; set; }
    public TypeQuestion Type { get; set; } // Type of question (e.g., MCQ, True/False, etc.)

    public Answer[] Answers { get; set; } = [];
    public string RightAnswer { get; set; } = string.Empty;
    public string? StudentAnswer { get; set; }


    public abstract void ShowQuestion();
}
