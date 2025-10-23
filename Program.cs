using OOP_App.Exam_structure;

namespace OOP_App
{
    internal class Program
    {
        static Dictionary<int, Dictionary<string, Exam>>? all_subjects;

        static void Run()
        {
            if (all_subjects == null)
            {
                all_subjects = new Dictionary<int, Dictionary<string, Exam>>();
            }
            bool Exit = false;
            while(Exit == false)
            {
                bool isValid = false;
                int option = 0;
                do
                {
                    Console.WriteLine("1 - Create Subject & Exam.");
                    Console.WriteLine("2 - Take an Exam.");
                    Console.WriteLine("3 - Exit.");
                    isValid = int.TryParse(Console.ReadLine(), out option);
                } while(!isValid);

                if (option == 1)
                {
                    bool isOkay = false;
                    Subject sb = new Subject();
                    do
                    {
                        if (!all_subjects.ContainsKey(sb.Subject_Id))
                        {
                            all_subjects[sb.Subject_Id] = new Dictionary<string, Exam>();
                            sb.Create_Exam();
                            all_subjects[sb.Subject_Id][sb.Subject_Name] = sb.Subject_Exam;
                            isOkay = true;
                        }
                    } while(!isOkay);
                    sb.Print_SubjectDetails();
                }
                else if (option == 2)
                {
                    bool isOkay = false;
                    do
                    {
                        Console.Write("What subject ID do u want to take its exam?");
                        int.TryParse(Console.ReadLine(), out int id);
                        if (all_subjects.ContainsKey(id))
                        {
                            var innerValues = all_subjects[id];
                            Exam exam = innerValues.Values.FirstOrDefault();
                            List<string> userAnswers = new List<string>(exam.NumberOfQuestions);
                            exam.Print_Exam();
                            for (int i = 1; i <= userAnswers.Capacity; i++)
                            {
                                Console.Write($"Question number {i} answer: ");
                                string answer = Console.ReadLine();
                                userAnswers.Add(answer);
                            }
                            if (exam is Practical_Exam)
                            {
                                Practical_Exam pe = (Practical_Exam)exam;
                                pe.Show_Result();
                            }
                            exam.Calculate_Grade(userAnswers);
                            isOkay = true;
                        }
                        else
                        {
                            Console.WriteLine("There is no subject with this ID!");
                        }
                    } while(!isOkay);
                }
                else
                {
                    Exit = true;
                }
            }
        }
        static void Main(string[] args)
        {
            Run();
        }
    }
}
