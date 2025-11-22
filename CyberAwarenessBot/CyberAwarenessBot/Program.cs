

namespace CyberAwarenessBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Utilities.PlayVoiceGreeting();         // Step 1: Welcome audio
            Utilities.DisplayAsciiArt();           // Step 2: Display banner

            Chatbot bot = new Chatbot();
            string userName = bot.GreetUser();     // Step 3: Ask for user name
            bot.StartChat();                       // Step 4: Begin main conversation
        }
    }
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


    

