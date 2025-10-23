using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal abstract class Exam
    {
        internal protected static float TimeOfExam { get; set; }
        internal protected int NumberOfQuestions { get; set; }

        internal protected Question?[] Questions_list;
        public Exam()
        {
        }

        public abstract void Implement_Exam();

        public abstract void Print_Exam();

        public abstract void Calculate_Grade(List<string> User_Answers);

    }
}
