using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal class Subject
    {
        public int Subject_Id { get; set; }
        public string? Subject_Name { get; set; }
        internal Exam? Subject_Exam;

        public Subject()
        {
            Console.WriteLine("Welcome instructor.");
            bool isValid = false;
            do
            {
                Console.Write("Enter the subject Id: ");
                isValid = int.TryParse(Console.ReadLine(), out int sb_id);
                Subject_Id = sb_id;
            } while(!isValid);
            Console.Write("Enter the subject name: ");
            Subject_Name = Console.ReadLine();
        }

        public void Create_Exam()
        {
            bool isOkay = false;
            bool isValid = false;
            do
            {
                Console.WriteLine("1 - Practical Exam");
                Console.WriteLine("2 - Final Exam");
                Console.Write("Enter the subject exam type: ");
                isValid = int.TryParse(Console.ReadLine(), out int choice);
                if (choice != 1 && choice != 2)
                {
                    Console.WriteLine("Invalid choice!");
                    isOkay = false;
                }
                else
                {
                    if (choice == 1)
                    {
                        Subject_Exam = new Practical_Exam();
                    }
                    else
                    {
                        Subject_Exam = new Final_Exam();
                    }
                    isOkay = true;
                }
            } while (!isValid || !isOkay);

            if(Subject_Exam != null)
            {
                Console.WriteLine("Exam Created Successfully!");
            }
            else
            {
                Console.WriteLine("Something Went Wrong, please recreate the exam again!");
            }
        }

        public void Print_SubjectDetails()
        {
            Console.WriteLine("====== Subject Details ======");
            Console.WriteLine($"Subject Id: {Subject_Id}");
            Console.WriteLine($"Subject Name: {Subject_Name}");
            string? type;
            if(Subject_Exam is Practical_Exam)
            {
                type = "Practical Exam";
            }
            else
            {
                type = "Final Exam";
            }
            Console.WriteLine($"Subject Exam type: {type}");
            Console.WriteLine("=============================");
        }
    }
}
