using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberAwarenessBot
{
    class Chatbot
    {
        private readonly ResponseManager _responseManager;
        private readonly SentimentAnalyzer _sentimentAnalyzer;
        private readonly MemoryManager _memoryManager;

        public Chatbot()
        {
            _responseManager = new ResponseManager();
            _sentimentAnalyzer = new SentimentAnalyzer();
            _memoryManager = new MemoryManager();
        }

        public string GreetUser()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===============================");
            Console.WriteLine(" CYBERSECURITY AWARENESS BOT");
            Console.WriteLine("===============================\n");
            Console.ResetColor();

            Console.Write(" What is your name? ");
            string name = Console.ReadLine();
            _memoryManager.StoreName(name);

            Console.ForegroundColor = ConsoleColor.Blue;
            Utilities.TypeLine($"\n Hello, {name}! I’m your cybersecurity assistant. Let's stay safe online together!\n");
            Console.ResetColor();

            return name;
        }

        public void StartChat()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=============================");
            Console.WriteLine(" CYBERSECURITY Q&A SECTION");
            Console.WriteLine("=============================\n");
            Console.ResetColor();

            Console.WriteLine(" Type 'exit' anytime to end the chat.");

            while (true)
            {
                Console.Write("\n Ask me something: ");
                string input = Console.ReadLine()?.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" That input was empty. Please type something.");
                    Console.ResetColor();
                    continue;
                }

                if (input == "exit")
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Utilities.TypeLine("\n Thank you for chatting. Stay safe online! ");
                    Console.ResetColor();
                    break;
                }

                string sentiment = _sentimentAnalyzer.AnalyzeSentiment(input);
                string memoryRef = _memoryManager.GeneratePersonalisedResponse(input);
                string keywordResponse = _responseManager.GetKeywordResponse(input);

                if (!string.IsNullOrEmpty(sentiment))
                {
                    Utilities.TypeLine(sentiment);
                }

                if (!string.IsNullOrEmpty(memoryRef))
                {
                    Utilities.TypeLine(memoryRef);
                }

                if (!string.IsNullOrEmpty(keywordResponse))
                {
                    Utilities.TypeLine(keywordResponse);
                }
                else
                {
                    Utilities.TypeLine(" I'm not sure I understand. Can you try rephrasing or ask about cybersecurity topics like phishing, password safety, or scams?");
                }
            }
        }
    }
}
