public class PracticalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine("=== Practical Exam ===\n");

        // الطالب يجاوب
        foreach (var q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your Answer (enter option number): ");
            q.StudentAnswer = Console.ReadLine();
        }
        //نعرض الاجابة الصحيحه بس الدرجه لا
        Console.WriteLine("\n--- Correct Answers ---");
        foreach (var q in Questions)
        {
            Console.WriteLine($"{q.Body} Correct Answer: {q.RightAnswer}");
        }

    }
}



