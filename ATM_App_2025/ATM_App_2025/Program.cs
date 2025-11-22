using Figgle;

namespace ATM_App_2025
{
     class Program
    {
        //method to displa a formatted decorative border for UI readability
        static void DrawBorder(string title )
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed; //set the colour to dark red
            //renders ASCII art for the title / logo
            string titleFormatted = FiggleFonts.Small.Render(title).TrimEnd();

            //determine the border length based on the title text width
            int borderLength = titleFormatted.Split('\n')[0].Length

                Console.WriteLine(new string('*', borderLength));//print the top border
            Console.WriteLine(titleFormatted); //displays the ASCII title
            Console.WriteLine(new string('*', borderLength)); //prints the bottom border
            Console.ResetColor(); //resets the text colour to the default
        }
        static void ShowWelcomeScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;//set the colour to cyan
            Console.WriteLine(FiggleFonts.SmallCaps.Render("ATM SYSTEM"));
            Console.ResetColor();
            Console.WriteLine("\nPlease enter to continue...");
            Console.ReadLine(); //waits for the user input

            // method to display the ATM menu
            static void DisplayMenu()
            {
                DrawBorder("ATM MENU"); //SETS THE title text to be displayed 
                Console.ForegroundColor = ConsoleColor.DarkYellow; ///sets the text colour for the menu option
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2.Deposit Money");
                Console.WriteLine("3.Withdraw Money ");
                Console.WriteLine("4.Exit");
            }
            static void ProcessATM(User user, BankAccount account)
            {
                string choice;
                do
                {
                    DisplayMenu(); //show the menu
                    choice = Console.ReadLine()?.Trim(); //read the user input
                    switch (choice)
                    {
                        // 4 case options 
                        //in each of the case options, draw a border for the title
                        //green for positive msg & red for any alert statements
                        //ensure to have a default case as well

                        case "1": //check account balance
                            DrawBorder("Check Balance");
                            Console.WriteLine($"Hello {user.Name}, Your current balance is : ${account.Balance}");
                            break;

                        case "2"://deposit money
                            DrawBorder("Deposit Money");
                            Console.WriteLine($"Enter the amount to deposit: ");
                            //if statement to check that a valid amount is being captured for the proposed deposit
                            //if true: Display a message in green to indicate successful deposit
                            //if false: Display a message in red to indicate unsuccessful attempt/ invalid deposit amount
                            if (double.TryParse(Console.ReadLine(),out double deposit) && deposit > 0)
                            {
                                account.Deposit(deposit);
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Successfullt deposited ${deposit}, New Balance: ${account.Balance}");
                                Console.ResetColor();
                            }
                            else 
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid deposit");
                                Console.ResetColor();
                            }
                            break;
                        case "3": //withdraw money
                            //prompt the user for the amount to withdraw
                            //Nested if-else statement to check & validate the action
                            if()
                            {
                                if()
                                { }
                                else { }
                            }
                            else { }

                            break;
                        case "4": //exit option
                            DrawBorder("Thank You!");
                            Console.WriteLine("Have a great day!");
                            break;

                        default: // handle any invalid options
                            Console.WriteLine("Invalid option, please try again!");
                            Console.ResetColor();
                            break;


                                break;
                    }
                } while (choice != "4");
            }
        }
        //method to hold the ASCII Art/Logo to simulatean ATM Welcome screen
        static void Main(string[] args)
        {
            //the below should be in a try-catch-finally block
            //show a welcome screen
            //read the user's name
            //read the user's account number
            //validation for the above 2 inputs

            //create a user object
            //create a bankaccount object (parameterised constructor>>>initial acc balance)
            //ProcessATM() ---start the atm interaction
        }
    }
}
