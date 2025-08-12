using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Oop
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            int totalMarks = 0;
            int score = 0;
            var startTime = DateTime.Now;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer: ");
                int userAnswer = int.Parse(Console.ReadLine());

                totalMarks += q.Mark;
                if (userAnswer == q.RightAnswerId)
                {
                    score += q.Mark;
                }
                Console.WriteLine("   ");

                Console.WriteLine($"You answered: {userAnswer}");
                Console.WriteLine($"Correct Answer: {q.RightAnswerId}\n");
            }
            var endTime = DateTime.Now; 
            var duration = endTime - startTime;
            Console.WriteLine("  ");

            Console.WriteLine($"Exam Finished!");
            Console.WriteLine($"Your Score: {score}/{totalMarks}");
            Console.WriteLine($"Time Taken: {duration.Minutes} minutes {duration.Seconds} seconds");
        }
    }


}
