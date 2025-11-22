using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    
     public class QuizManager
    {
        private List<QuizQuestion> questions = new List<QuizQuestion>();
        private int currentQuestionIndex = 0;
        private int score = 0;

        public QuizManager()
        {
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            // Add your 10 cybersecurity questions here
            questions.Add(new QuizQuestion
            {
                QuestionText = "What should you do if you receive a suspicious email asking for your password?",
                Options = new List<string> {
                "Reply with your password",
                "Delete the email",
                "Report the email as phishing",
                "Ignore it"
            },
                CorrectAnswerIndex = 2,
                Explanation = "Correct! Reporting phishing emails helps prevent scams."
            });

            // Add more questions...
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (currentQuestionIndex < questions.Count)
                return questions[currentQuestionIndex];
            return null;
        }

        public bool CheckAnswer(int answerIndex)
        {
            bool isCorrect = questions[currentQuestionIndex].CorrectAnswerIndex == answerIndex;
            if (isCorrect) score++;
            currentQuestionIndex++;
            return isCorrect;
        }

        public int GetScore() => score;
        public int GetTotalQuestions() => questions.Count;
        public void ResetQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
        }
    }
}
