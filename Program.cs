using Exam_Oop.Tr;

namespace Exam_Oop
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter Subject ID: ");
            int subId = int.Parse(Console.ReadLine());
            Console.Write("Enter Name Of Exam : ");
            string subName = Console.ReadLine();

            Subject subject = new Subject(subId, subName);

            Console.Write("Enter Exam Type (1 to Final, 2 to Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter Exam Time (30 min to 180 min): ");
            int time = int.Parse(Console.ReadLine());
            Console.Write("Enter Number of Questions: ");
            int numQ = int.Parse(Console.ReadLine());

            Exam exam = examType == 1 ? new FinalExam(time, numQ) : new PracticalExam(time, numQ);

            for (int i = 0; i < numQ; i++)
            {
                Console.WriteLine($"Question {i + 1}:");
                Console.Write("Enter Head of Qusetion : ");
                string header = Console.ReadLine();
                Console.Write("Enter your Qusetion: ");
                string body = Console.ReadLine();
                Console.Write("Enter Mark: ");
                int mark = int.Parse(Console.ReadLine());

                Console.Write("Enter Question Type (1 to MCQ, 2 to True/False): ");
                int qType = int.Parse(Console.ReadLine());

                int ansCount = 3; 
                Answer[] answers = new Answer[ansCount];

                for (int j = 0; j < ansCount; j++)
                {
                    Console.Write($"Answer {j + 1} text: ");
                    string ansText = Console.ReadLine();
                    answers[j] = new Answer(j + 1, ansText);
                }

                Console.Write("Enter Right Answer ID: ");
                int rightAnsId = int.Parse(Console.ReadLine());

                Question question;
                if (qType == 1)
                    question = new MCQQS(header, body, mark, answers, rightAnsId);
                else
                    question = new TrflsQs(header, body, mark, answers, rightAnsId);

                exam.Questions[i] = question;
            }

            subject.CreateExam(exam);
            Console.WriteLine( "  ");

            Console.WriteLine($"Starting Exam for {subject.SubjectName} ( Y / N )");
            string yorn = Console.ReadLine();
            if (yorn.ToLower() == "y")
            {
                subject.Exam.ShowExam();
            }
            else
            {
                Console.WriteLine("When you steady write Y");
            }

        }
    }
}
