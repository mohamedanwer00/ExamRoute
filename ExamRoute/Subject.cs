public class Subject
{
    #region properties

    public int Id { get; set; }
    public string Name { get; set; }
    public Exam Exam { get; set; }
    #endregion

    #region enums
    public enum TypeExam
    {
        Practical = 1,
        Final = 2
    }
    public enum TypeQuestion
    {
        MCQ = 1,
        TrueFalse = 2
    }
    #endregion


    #region constructor
    public Subject(int id, string name)
    {
        Id = id;
        Name = name;
    }
    #endregion

    #region methods
    public void CreateExam()
    {
        Console.Write("Enter Type Of Exam (1: Practical, 2: Final): ");
        int examType = int.Parse(Console.ReadLine());

        Console.Write("Enter Number Of Questions: ");
        int numberOfQuestions = int.Parse(Console.ReadLine());

        Console.Write("Enter Time Of Exam (minutes): ");
        double timeOfExam = double.Parse(Console.ReadLine());

        if (examType == (int)TypeExam.Practical)
            Exam = new PracticalExam();
        else
            Exam = new FinalExam();

        Exam.NumerOfQuestions = numberOfQuestions;
        Exam.TimeOfExam = timeOfExam;
        Exam.Questions = new Question[numberOfQuestions];

        for (int i = 0; i < numberOfQuestions; i++)
        {
            Console.WriteLine($"\n--- Creating Question {i + 1} ---");

            Question qObj;

            if (Exam is PracticalExam)
            {
                qObj = new MCQQuestion();
            }
            else // FinalExam
            {
                Console.Write("Enter Question Type (1: MCQ, 2: True/False): ");
                int questionType = int.Parse(Console.ReadLine());

                qObj = (questionType == (int)TypeQuestion.MCQ) ? new MCQQuestion() : new TrueFalseQuestion();
            }

            Console.Write("Enter Question Header: ");
            qObj.Header = Console.ReadLine();

            Console.Write("Enter Question Body: ");
            qObj.Body = Console.ReadLine();

            Console.Write("Enter Question Marks: ");
            qObj.Marks = int.Parse(Console.ReadLine());

            if (qObj is MCQQuestion mcq)
            {
                Console.Write("Enter number of options: ");
                int numberOfAnswers = int.Parse(Console.ReadLine());
                mcq.Answers = new Answer[numberOfAnswers];

                for (int j = 0; j < numberOfAnswers; j++)
                {
                    Console.Write($"Option {j + 1}: ");
                    mcq.Answers[j] = new Answer { Id = j + 1, AnswerText = Console.ReadLine() };
                }

                Console.Write("Enter the correct option number: ");
                string correctAnswer = Console.ReadLine();
                mcq.RightAnswer = correctAnswer;
            }
            else if (qObj is TrueFalseQuestion tfq)
            {
                Console.Write("Enter the correct option number (1 = True, 2 = False): ");
                string correctAnswer = Console.ReadLine();
                tfq.RightAnswer = correctAnswer;
            }

            Exam.Questions[i] = qObj;
        }
    }
#endregion

}
