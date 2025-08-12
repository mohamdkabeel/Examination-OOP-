using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Oop.Tr
{
    public class TrflsQs:Question
    {
        public TrflsQs(string header, string body, int mark, Answer[] answers, int rightAnswerId)
            : base(header, body, mark, answers, rightAnswerId) { }

        public override void ShowQuestion()
        {
            Console.WriteLine($"[True/False] {Header}: {Body} ({Mark} marks)");
            foreach (var ans in AnswerList)
            {
                Console.WriteLine($"{ans.AnswerId}. {ans.AnswerText}");
            }
        }
    }
}
