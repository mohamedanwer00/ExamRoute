public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion()
    {
        Answers = new Answer[]
        {
            new Answer { Id = 1, AnswerText = "True" },
            new Answer { Id = 2, AnswerText = "False" }
        };
    }

    public override void ShowQuestion()
    {
        Console.WriteLine($"{Header}: {Body}");
        foreach (var ans in Answers)
        {
            Console.WriteLine($"{ans.Id}. {ans.AnswerText}");
        }

    }
}
