using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CybersecurityAwarenessbotGUI.Models;

namespace CybersecurityAwarenessbotGUI.Services
{
    class QuizManager
    {
        public List<QuizQuestion> Questions { get; private set; }
        public int CurrentIndex { get; private set; }
        public int Score { get; private set; }

        public QuizManager()
        {
            CurrentIndex = 0;
            Score = 0;
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            Questions = new List<QuizQuestion>
            {
                new QuizQuestion("What does MFA stand for?", new[] { "Multi-Factor Authentication", "Many Firewall Applications", "Mobile Firewall Access", "Multiple File Authorization" }, 0),
                new QuizQuestion("True or False: You should reuse passwords for convenience.", new[] { "True", "False" }, 1),
                new QuizQuestion("Which of these is a strong password?", new[] { "123456", "password", "T3$t!ngP@55", "qwerty" }, 2),
                new QuizQuestion("Which of the following is the most secure way to store your passwords?", new[] { "Write them on paper", "Use a password manager", "Save them in a browser", "Remember only weak passwords" }, 1),
                new QuizQuestion("What is two-factor authentication (2FA)?",new[] { "Using two usernames", "Logging in from two devices", "Using password + another verification method", "Typing password twice" }, 2),
                new QuizQuestion("Which type of malware demands payment to unlock your files?",new[] { "Adware", "Spyware", "Ransomware", "Trojan" }, 2),
                new QuizQuestion("True or False: Antivirus software guarantees 100% protection from threats.",new[] { "True", "False" }, 1),
                new QuizQuestion("What should you do if you receive a suspicious email with an attachment?",new[] { "Open it to check what's inside", "Forward it to friends", "Delete it immediately", "Reply asking if it's safe" }, 2),
                new QuizQuestion("Which of the following is a sign of a phishing website?",new[] { "HTTPS in the URL", "Well-known domain", "Grammar mistakes and suspicious links", "Secure padlock symbol" }, 2),
                new QuizQuestion("Why should you avoid public Wi-Fi for sensitive transactions?",new[] { "It is slow", "It may be monitored or intercepted", "It requires a password", "It uses Bluetooth" }, 1),
                new QuizQuestion("What does a firewall do?",new[] { "Keeps your files organized", "Protects your computer from overheating", "Monitors and controls network traffic", "Provides internet access" }, 2),
                new QuizQuestion("What is 'social engineering' in cybersecurity?",new[] { "Hacking a database", "Tricking people into giving personal info", "Designing secure systems", "Building secure social networks" }, 1),
                new QuizQuestion("What is the best practice for creating a secure password?",new[] { "Your birth date", "123456", "Your name", "A mix of letters, numbers, and symbols" }, 3),
                new QuizQuestion("True or False: Clicking unknown links can lead to malware infection.",new[] { "True", "False" }, 0),

                
            };
            Questions = Questions.OrderBy(q => Guid.NewGuid()).ToList();
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (CurrentIndex < Questions.Count)
                return Questions[CurrentIndex];
            return null;
        }

        public bool SubmitAnswer(int selectedOptionIndex)
        {
            bool correct = selectedOptionIndex == Questions[CurrentIndex].CorrectOptionIndex;
            if (correct) Score++;
            CurrentIndex++;
            return correct;
        }

        public bool HasMoreQuestions()
        {
            return CurrentIndex < Questions.Count;
        }
    }
}

