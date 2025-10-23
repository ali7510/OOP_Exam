using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal class Final_Exam : Exam
    {
        private TF_Question[] tF_Question_list;
        private int num_mcq;
        private int num_tf;
        public Final_Exam()
        {
            Console.WriteLine("===================== Creating Final Exam =====================");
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
            num_mcq = (int)Math.Ceiling((double)NumberOfQuestions / 2);
            num_tf = NumberOfQuestions - num_mcq;
            Questions_list = new MCQ_Question[num_mcq];
            tF_Question_list = new TF_Question[num_tf];
            Implement_Exam();
        }
        public override void Implement_Exam()
        {
            int i = 1;
            for(; i <= num_mcq; i++)
            {
                Console.WriteLine($"Question {i}.");
                Questions_list[i-1] = new MCQ_Question();
            }
            for(int j = 1; j <= num_tf; j++)
            {
                Console.WriteLine($"Question {num_mcq+j}.");
                tF_Question_list[j-1] = new TF_Question();
            }
        }

        public override void Print_Exam()
        {
            Console.WriteLine("====== Final Exam ======");
            if (Questions_list is null || Questions_list.Any(a => a is null) || tF_Question_list is null || tF_Question_list.Any(a => a is null))
            {
                Console.WriteLine("Questions not entered yet.");
            }
            else
            {
                foreach (MCQ_Question q in Questions_list)
                {
                    Console.WriteLine(q.ToString());
                }
                foreach (TF_Question question in tF_Question_list)
                {
                    Console.WriteLine(question.ToString());
                }
            }
        }

        public override void Calculate_Grade(List<string> User_Answers)
        {
            Console.WriteLine("=========== Calculating your Grade ... ===========");
            double total = 0;
            double user_grade = 0;
            foreach(MCQ_Question? question in Questions_list)
            {
                total += question?.Mark??0;
            }     
            foreach(TF_Question q in tF_Question_list)
            {
                total += q?.Mark??0;
            }
            if(User_Answers is null || User_Answers.Any(a=>a is null))
            {
                Console.WriteLine("User answers are not completed, please try again!");
                return;
            }
            
            for(int i = 0; i <  Questions_list.Length; i++)
            {
                if (User_Answers?[i] == Questions_list[i]?.Answer_list.Last()?.Answer_Text)
                {
                    user_grade += Questions_list[i]?.Mark??0;
                }
            }
            int offset = Questions_list.Length;
            for (int j = 0; j<tF_Question_list.Length; j++)
            {
                if (User_Answers?[j+offset] == tF_Question_list[j]?.Answer_list.Last()?.Answer_Text)
                {
                    user_grade += tF_Question_list[j]?.Mark ?? 0;
                }
            }
            Console.WriteLine($"You got {user_grade}/{total}");
        }
    }
}
