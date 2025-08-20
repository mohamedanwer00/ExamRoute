public abstract class Exam
{
    public double TimeOfExam { get; set; }
    public int NumerOfQuestions { get; set; }
    public Question[] Questions { get; set; }
    public TypeExam Type { get; set; }

    public abstract void ShowExam();
}
