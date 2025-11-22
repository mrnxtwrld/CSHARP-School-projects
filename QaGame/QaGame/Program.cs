using System;
using System.Collections.Generic;
using System.Media;

namespace QaGame
{
    class Program
    {
        static void Main()
        {
            // Step 1: Prepare Questions
            Dictionary<string, string> questions = new Dictionary<string, string>()
            {
                {"What is the capital of France?", "paris"},
                {"What is the largest planet?", "jupiter"},
                {"What is 5 + 7?", "12"},
                {"What color do you get when you mix red and blue?", "purple"},
                {"Which animal is known as the king of the jungle?", "lion"}
            };

            // Step 2: Welcome User
            Console.WriteLine("==================================");
            Console.WriteLine("🎮 Welcome to the Q&A Game!");
            Console.WriteLine("==================================");
            Console.WriteLine("You will be asked 5 questions. Type your answers and hit Enter.\n");

            // Step 3: Load Sound Files
            SoundPlayer correctSound = new SoundPlayer();
            correctSound.SoundLocation = "gong-sound-effect-308757.wav";
            correctSound.Load();

            SoundPlayer wrongSound = new SoundPlayer();
            wrongSound.SoundLocation = "buzzer-or-wrong-answer-20582.wav";
            wrongSound.Load();


            // Step 4: Ask Questions
            foreach (var pair in questions)
            {
                Console.WriteLine(pair.Key);
                Console.Write("Your answer: ");
                string userAnswer = Console.ReadLine().Trim().ToLower();

                // Step 5: Check Answer
                if (userAnswer == pair.Value.ToLower())
                {
                    correctSound.Play();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ Correct!\n");
                    score++;
                }
                else
                {
                    wrongSound.Play();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Incorrect! The correct answer was: {pair.Value}\n");
                }

                Console.ResetColor();
                System.Threading.Thread.Sleep(1000); // Wait 1 second for sound
            }

            // Step 6: End of Game
            Console.WriteLine("🎉 End of game!");
            Console.WriteLine($"Your final score: {score}/{questions.Count}");
        }
    }
}
