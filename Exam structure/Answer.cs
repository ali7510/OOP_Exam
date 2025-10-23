using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_App.Exam_structure
{
    internal class Answer
    {
        public int Answer_Id { get; set; }
        public string? Answer_Text { get; set; }

        public override string ToString()
        {
            return $"{Answer_Id} - {Answer_Text}";
        }
    }
}
