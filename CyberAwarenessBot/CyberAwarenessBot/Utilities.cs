using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace CyberAwarenessBot
{
    class Utilities
    {
        public static void PlayVoiceGreeting()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("welcome.wav");
                player.Load();
                player.PlaySync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error playing audio: " + ex.Message);
            }
        }

        public static void DisplayAsciiArt()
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

        public static void TypeLine(string message, int delay = 30)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }
    }
}
