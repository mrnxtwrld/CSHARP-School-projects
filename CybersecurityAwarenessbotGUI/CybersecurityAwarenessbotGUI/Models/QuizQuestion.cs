using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessbotGUI.Models
{
    class QuizQuestion
    {
        public string QuestionText { get; set; }
        public string[] Options { get; set; }
        public int CorrectOptionIndex { get; set; } // 0-based index

        public QuizQuestion(string questionText, string[] options, int correctIndex)
        {
            QuestionText = questionText;
            Options = options;
            CorrectOptionIndex = correctIndex;
        }
    }
}
