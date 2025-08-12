using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Oop
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer: ");
                int userAnswer = int.Parse(Console.ReadLine());

                Console.WriteLine($"Correct Answer: {q.RightAnswerId}");
            }
        }
    }
}
