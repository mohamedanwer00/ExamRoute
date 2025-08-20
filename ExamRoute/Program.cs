using System.Diagnostics;
public class Program
{
    public static void Main(string[] args)
    {
        Subject subject = new Subject(1, "C#");
        subject.CreateExam();

        Console.Clear();
        Console.Write("Do You Want To Start The Exam (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
        {
            Stopwatch sw = Stopwatch.StartNew();
            subject.Exam.ShowExam();
            sw.Stop();

            Console.WriteLine($"\nElapsed Time = {sw.Elapsed}");
        }
        else
        {
            Console.WriteLine("Exam Not Started.");
        }

    }
}