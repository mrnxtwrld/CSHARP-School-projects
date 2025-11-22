namespace Interfaces_PaymentSystem_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select your payment option:");
            Console.WriteLine("1. Credit Card:");
            Console.WriteLine("2. PayPal:");
            Console.WriteLine("3. Cryptocurrency:");
            Console.WriteLine("4. Exit");

            //prompt your for their choice
            //store the user response in a variable
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();
            //convert string to interger using Tryparse

            //use a switch case gto call the correct choice >>> implement the  interface here
            IPayment paymentMethod; //creating an instance of the interface class
            switch (choice) 
            {
                case "1":
                    paymentMethod = new CreditCardPayment();
                    //at this point we are leveraging the interface base class to create the child object
                    break;

                case "2":
                    paymentMethod = new PayPalPayment();
                    //at this point we are leveraging the interface base class to create the child object
                    break;

                case "3":
                    paymentMethod = new CryptoPayment();
                    //at this point we are leveraging the interface base class to create the child object
                    break;

                case "4":
                    Console.WriteLine("Exiting the program. Good Day!");
                    break;
                default:
                    Console.WriteLine("Error: Invalid choice entered");
                    return;
            }
            //prompt the user to enter the amount to pay
            Console.Write("Enter the amount to pay: ");
            if (double.TryParse(Console.ReadLine(), out double amount)&& amount >0)
            {
                //instantiate the paymentprocessor with the selected payment method
                PaymentProcessor processor = new PaymentProcessor(paymentMethod);
                processor.ProcessPay(amount);
            }
            else
            {
                //handle invalid payment amount 
                Console.WriteLine("Error: Invalid amount entered. Please enter a position number.");
            }
        }
    }
}
