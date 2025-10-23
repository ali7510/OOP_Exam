using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal abstract class Question
    {
        internal protected string? Header { get; set; }
        internal protected string? Body { get; set; }
        internal protected double Mark { get; set; }
        internal protected Answer?[] Answer_list; 

        public Question()
        {

        }

        public void Enter_Question()
        {
            bool isValid = false;
            do
            {
                Console.WriteLine("Enter Question Header: ");
                Header = Console.ReadLine();
                if (Header !="")
                {
                    isValid = true;
                }
            }while(!isValid);
            isValid = false;
            do
            {
                Console.WriteLine("Enter Question Body: ");
                Body = Console.ReadLine();
                if (Body !="")
                {
                    isValid = true;
                }
            } while (!isValid);
            isValid = false;
            double m = 0;
            do
            {
                Console.Write("Enter Question Mark: ");
                isValid = double.TryParse(Console.ReadLine(), out m);
            } while (!isValid);
            Mark = m;
            Enter_Answer();
        }

        public abstract void Enter_Answer();

    }
}
