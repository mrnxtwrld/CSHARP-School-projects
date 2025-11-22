using System.Media;

namespace Sound_Demo_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create an object from the SoundPlayer class &
            //pass along the name of the sound file with the extension
            //in the constructor

            SoundPlayer player = new SoundPlayer("sci-fi-sound-effect-designed-circuits-hum-24-200825.wav");

            //prompt the user type 'play a sound' & press ENTER to hear the sound
            //pronpt user to type 'exit' to quit
            Console.WriteLine("Type 'play' & press ENTER to hear a sound");
            Console.WriteLine("Type 'Exit' to quit.");

            //while loop& if-else
           while (true)
            {
                Console.WriteLine("Enter command: ");
                string input = Console.ReadLine()?.Trim().ToLower(); //read input

                if (input == "play")
                {
                    Console.WriteLine("Playing sound...");
                    player.Play(); //play the sound
                }
                else if (input == "exit")
                {
                    Console.WriteLine("Exiting the program.");
                    break;
                }
                else 
                {
                    Console.WriteLine("Invalid command! Type 'play' to hear a sound");
                }
            }
           
        }
    }
}
