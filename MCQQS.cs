using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Oop
{
    public class MCQQS : Question
    {
        public MCQQS(string header, string body, int mark, Answer[] answers, int rightAnswerId)
        : base(header, body, mark, answers, rightAnswerId) { }

        public override void ShowQuestion()
        {
            Console.WriteLine($"[MCQ] {Header}: {Body} ({Mark} marks)");
            foreach (var ans in AnswerList)
            {
                Console.WriteLine($"{ans.AnswerId}. {ans.AnswerText}");
            }
        }

    }
}
