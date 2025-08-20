public class MCQQuestion : Question
{
    public override void ShowQuestion()
    {
        Console.WriteLine($"{Header}: {Body}");
        foreach (var ans in Answers)
        {
            Console.WriteLine($"{ans.Id}. {ans.AnswerText}");
        }
            
    }
}
