using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal class MCQ_Question : Question
    {
        public MCQ_Question()
        {
            Answer_list = new Answer[5];
            Console.WriteLine("MCQ Question :-");
            Enter_Question();
        }

        public override void Enter_Answer()
        {
            for(int i = 1; i <= 4; i++)
            {
                string? ans_text;
                do
                {
                    Console.Write($"Enter the answer number {i}: ");
                    ans_text = Console.ReadLine();
                } while (ans_text =="");
                Answer_list[i - 1] = new Answer()
                {
                    Answer_Id = i,
                    Answer_Text = ans_text
                };
                if (i == 4)
                {
                    string[] answers = { "1", "2", "3", "4" };
                    bool isOkay = false;
                    do
                    {
                        Console.WriteLine("Which of the previous answers is the correct one?");
                        string? choice = Console.ReadLine();
                        if (answers.Contains(choice))
                        {
                            Answer_list[i] = new Answer()
                            {
                                Answer_Id = i,
                                Answer_Text = choice
                            };
                            isOkay = true;
                        }
                    } while (!isOkay);
                }
            }
        }

        public override string ToString()
        {
            if (Answer_list == null || Answer_list.Any(a => a == null))
                return $"Header: {Header}\nBody: {Body}\n(Answers not entered yet)";

            return $"Header: {Header}.\nBody: {Body}\n" +
                   $"{Answer_list[0]}\t{Answer_list[1]}\t{Answer_list[2]}\t{Answer_list[3]}";
        }


    }
}
