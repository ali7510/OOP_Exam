using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal class Practical_Exam : Exam
    {
        public Practical_Exam()
        {
            Console.WriteLine("===================== Creating Practical Exam =====================");
            bool isValid = false;
            do
            {
                Console.Write("Enter the Time of Exam: ");
                isValid = float.TryParse(Console.ReadLine(), out float t);
                TimeOfExam = t;
            } while (!isValid);
            isValid = false;
            do
            {
                Console.Write("Enter the number of questions: ");
                isValid = int.TryParse(Console.ReadLine(), out int n);
                NumberOfQuestions = n;
            } while (!isValid);
            Questions_list = new MCQ_Question[NumberOfQuestions];
            Implement_Exam();
        }
        public override void Implement_Exam()
        {
            for(int i = 1; i <= NumberOfQuestions; i++)
            {
                Console.WriteLine($"Question {i}.");
                Questions_list[i - 1] = new MCQ_Question();
            }
        }

        public override void Print_Exam()
        {
            Console.WriteLine("====== Practical Exam ======");

            if (Questions_list is null ||  Questions_list.Any(a=>a is null))
            {
                Console.WriteLine("Questions not entered yet.");
            }
            else
            {
                foreach(MCQ_Question q in Questions_list)
                {
                    Console.WriteLine(q.ToString());
                }
                Console.WriteLine();
            }
        }

        public void Show_Result()
        { 
            Console.WriteLine("=========== The Model Answer ===========");
            for(int i = 1; i <= Questions_list?.Length; i++)
            {
                Console.WriteLine($"{i}) {Questions_list[i-1].Answer_list.Last().Answer_Text}");
            }
        }

        public override void Calculate_Grade(List<String> userAnswer)
        {
            Console.WriteLine("=========== Calculating your Grade ... ===========");

            double total = 0;
            foreach(Question q in Questions_list)
            {
                total += q.Mark;
            }
            double userGrade = 0;
            for(int i = 0; i < userAnswer.Count; i++)
            {
                if (userAnswer[i] is null)
                {
                    userGrade += 0;
                }
                else
                {
                    if(userAnswer[i] == Questions_list[i]?.Answer_list.Last()?.Answer_Text)
                    {
                        userGrade += Questions_list[i]?.Mark??0;
                    }
                    else
                    {
                        userGrade += 0;
                    }
                }
            }
            Console.WriteLine($"You got {userGrade}/{total}");
        }
    }
}
