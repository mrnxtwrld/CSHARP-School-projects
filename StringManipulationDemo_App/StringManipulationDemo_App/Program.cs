namespace StringManipulationDemo_App
{
     class Program
    {
        static void Main(string[] args)
        {
            //string interpolation
            //format input into a structured string
            //${}

            //CW: outputs text to the console but 
            // does not append a newline cahracter at the end
            Console.Write("Hello");

            //CWL: Similar to CW , it will append a newline character ,move the cusor to a new line
            Console.WriteLine("Bye");
            //Read(): reads the next character from the std input stream& returns as it as an interger
            //ReadLine(): returns as a string

            Console.WriteLine("Example 1: String Interpolation");
            Console.WriteLine("Enter your name: ");
            String name = Console.ReadLine();

            //a while loop to ensure the age entered is a valid interger.
            //continues to prompt should an invalid value be captured
            while (true)
            {//loop body
                //read  the input as a string & attempt to parse the string 
                //used along with the decision structure to valid the input 
                if (int.TryParse(input, out age))
                {
                    break; //exit the loop if the input is invalid
                }
                else 
                {
                    //letting the user know that they had captured a non valid value
                    Console.WriteLine("Please enter a valid age (numerical value);");
                }

            }
            //using string interpolation to construct& display a msg that combines both name &
            //age input captured $"String statement {variable name} "
            Console.WriteLine($"Hello, {name}! You are {age} years old!");
                   }
    }
}
