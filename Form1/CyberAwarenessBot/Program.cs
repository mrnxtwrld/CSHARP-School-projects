using System.Media;
using System.Runtime.ConstrainedExecution;

namespace CyberAwarenessBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayVoiceGreeting(); // step 1
            DisplayAsciiArt(); //step 2
            string userName = GreetUser();  // Step 3
            StartChat();              // Step 4
        }
        static void PlayVoiceGreeting()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("welcome.wav");
                player.Load();
                player.PlaySync(); // Waits until playback finishes
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error playing audio: " + ex.Message);
            }
        }
        static void DisplayAsciiArt()
        {
            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine(@"
  ██████╗ ██╗   ██╗██████╗ ███████╗██████╗ ███████╗██╗   ██╗███████╗
 ██╔═══██╗██║   ██║██╔══██╗██╔════╝██╔══██╗██╔════╝██║   ██║██╔════╝
 ██║   ██║██║   ██║██████╔╝█████╗  ██████╔╝█████╗  ██║   ██║███████╗
 ██║▄▄ ██║██║   ██║██╔═══╝ ██╔══╝  ██╔═══╝ ██╔══╝  ██║   ██║╚════██║
 ╚██████╔╝╚██████╔╝██║     ███████╗██║     ███████╗╚██████╔╝███████║
  ╚══▀▀═╝  ╚═════╝ ╚═╝     ╚══════╝╚═╝     ╚══════╝ ╚═════╝ ╚══════╝

 █▀▀ █▄░█ ▄▀█ █░█░█ █▀▀ █░░ █▀▀ █▀█ ▀█▀ ▄▀█ █▀█ █▀▄▀█ ▀█▀
 █▄▄ █░▀█ █▀█ ▀▄▀▄▀ ██▄ █▄▄ ██▄ █▀▄ ░█░ █▀█ █▄█ █░▀░█ ░█░

     Welcome to your Cybersecurity Awareness Assistant!
      Stay sharp. Stay safe. Stay secure. ZA
");

            Console.ResetColor();
        }
        static string GreetUser()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===============================");
            Console.WriteLine("🤖 CYBERSECURITY AWARENESS BOT");
            Console.WriteLine("===============================\n");
            Console.ResetColor();

            Console.Write("👤 What is your name? ");
            string name = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            TypeLine($"\n👋 Hello, {name}! I’m your cybersecurity assistant. Let's stay safe online together!\n");
            Console.ResetColor();

            return name;
        }


        static void StartChat()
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

                // 1. Check for empty input
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" That input was empty. Please type something.");
                    Console.ResetColor();
                    continue;
                }

                // 2. Exit condition
                if (input == "exit")
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine(" Thank you for chatting. Stay safe online! ");
                    Console.ResetColor();
                    break;
                }
                // Input Validation - Step 5
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❗ That input was empty. Please type something.");
                    Console.ResetColor();
                    continue;
                }

                if (input == "exit")
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    TypeLine("\n👋 Thank you for chatting. Stay safe online! 🔒");
                    Console.ResetColor();
                    break;
                }

                // 3. Recognized Questions
                if (input.Contains("how are you"))
                {
                    TypeLine(" I'm doing great, and ready to help you stay secure online!");
                }
                else if (input.Contains("purpose"))
                {
                    TypeLine(" My purpose is to teach you how to stay safe online by answering your cybersecurity questions.");
                }
                else if (input.Contains("what can") || input.Contains("ask"))
                {
                    TypeLine(" You can ask me about topics like phishing, password safety, and safe browsing habits.");
                }
                else if (input.Contains("phishing"))
                {
                    TypeLine(" Phishing is when scammers try to trick you into giving personal info. Never click suspicious links or share your details via email.");
                }
                else if (input.Contains("password"))
                {
                    TypeLine(" Use strong passwords with letters, numbers, and symbols. Avoid using the same password on multiple sites.");
                }
                else if (input.Contains("safe browsing"))
                {
                    TypeLine(" Be cautious about what you click. Use antivirus software and only visit trusted websites.");
                }
                else
                {
                    // 4. Unrecognized input
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    TypeLine(" I didn't quite understand that. Could you rephrase or try asking about cybersecurity topics like phishing, password safety, or safe browsing?");
                    Console.ResetColor();
                }
            }
        }

        static void TypeLine(string message, int delay = 30)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                System.Threading.Thread.Sleep(delay); // Simulates typing effect
            }
            Console.WriteLine();
        }
        /* Online site
        Title: C# Guide – Console Class
Author: Microsoft
Date: 2024
URL: https://learn.microsoft.com/en-us/dotnet/api/system.console
Accessed: 20 April 2025.

// Online site
Title: SoundPlayer Class(System.Media)
Author: Microsoft
Date: 2024
URL: https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer
Accessed: 20 April 2025.

// Online site
//Title: Cybersecurity Awareness Tips
//Author: South African Government
//Date: 2023
//URL: https://www.cybersecurityhub.gov.za/
//Accessed: 20 April 2025.

// Online site
//Title: ASCII Art Archive – Cybersecurity
//Author: ASCII Art Archive
//Date: 2023
//URL: https://www.asciiart.eu/computers/security
//Accessed: 20 April 2025.

// Online site
//Title: Creating A Simple Bot Application Using Microsoft Bot Framework
//Author: C# Corner
//Date: 2024
//URL: https://www.c-sharpcorner.com/article/creating-a-simple-bot-application-using-microsoft-bot-framew/
//Accessed: 20 April 2025.

/* Book
Title: Starting Out with Visual C#
Author: Tony Gaddis
Date: 2022
Edition: 5th Edition
Publisher: Pearson Education

// Book
Title: Cybersecurity for Beginners
Author: Raef Meeuwisse
Date: 2021
Edition: 2nd Edition
Publisher: Cyber Simplicity Ltd

        // Book
Title: Introduction to Cyber Security
Author: David Sutton
Date: 2020
Edition: 1st Edition
Publisher: BCS Learning & Development Limited

*/


    }
}
