public class FinalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine("=== Final Exam ===\n");

        int grade = 0;

        // الطالب يجاوب
        foreach (var q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your Answer (enter option number): ");
            q.StudentAnswer = Console.ReadLine();

            if (q.StudentAnswer == q.RightAnswer)
                grade += q.Marks;
        }

        // بعد الامتحان نعرض كل سؤال وإجابات الطالب + الصح 
        Console.WriteLine("\n--- Exam Review ---");
        foreach (var q in Questions)
        {
            Console.WriteLine($"{q.Body}");
            Console.WriteLine($"Your Answer: {q.StudentAnswer}");
            Console.WriteLine($"Correct Answer: {q.RightAnswer}\n");
        }

        Console.WriteLine($"Your Grade: {grade}/{Questions.Sum(x => x.Marks)}");
    }
}
