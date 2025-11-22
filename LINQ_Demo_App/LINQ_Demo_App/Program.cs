namespace LINQ_Demo_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //when creating a LINQ query expression, there are three parts
            //this applies to all Linq query operations
            //1. obtain The data source
            //2. create the query
            //3. execute the query

            //1. DATA SOURCE
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //2. CREATE THE QUERY
            
            var numQuery = from num in numbers //iterate through the numbers list
                           where (num % 2) == 0 //filter to only even numbers
                           select num; //select the even numbers
            Console.WriteLine("Result of the LINQ query expression");

            //3. EXECUTE THE QUERY
            foreach (var num in numQuery) //iterate through the results of the query
            {
                Console.WriteLine(num); //print each even number
            }
            //method syntax of the above LINQ query
            var numQueryMethod = numbers.Where(num => num % 2 == 0);
            Console.WriteLine("Result of the LINQ method syntax");
            foreach (var num in numQueryMethod) //iterate through the results of the method syntax query
            {
                Console.WriteLine(num); //print each even number
            }

            //example 2
            //change the query to filter numbers in descending order
            var numQueryDescending = from num in numbers //iterate through the numbers list
                                     
                                orderby num descending //order the results in descending order
                                     select num; //select the even numbers
            Console.WriteLine("Result of the LINQ method syntax");
            foreach (var num in numQueryMethod) //iterate through the results of the method syntax query
            {
                Console.WriteLine(num); //print each even number
            }
            //method syntax of the above LINQ query
            var numQueryDescendingMethod = numbers.OrderByDescending(num => num);
            Console.WriteLine("Result of the LINQ method syntax");
            foreach (var num in numQueryDescendingMethod) //iterate through the results of the method syntax query
            {
                Console.WriteLine(num); //print each even number
            }
            //example 3
            //change query to filter number greater than 5
            var numQueryGreaterThanFive = from num in numbers //iterate through the numbers list
                                          where num > 5 //filter to only numbers greater than 5
                                          select num; //select the numbers greater than 5
            Console.WriteLine("Result of the LINQ query expression for numbers greater than 5");
            foreach (var num in numQueryGreaterThanFive) //iterate through the results of the query
            {
                Console.WriteLine(num); //print each number greater than 5
            }
            //method syntax of the above LINQ query
            var numQueryGreaterThanFiveMethod = numbers.Where(num => num > 5);
            Console.WriteLine("Result of the LINQ method syntax for numbers greater than 5");
            foreach (var num in numQueryGreaterThanFiveMethod) //iterate through the results of the method syntax query
            {
                Console.WriteLine(num); //print each number greater than 5
            }
            //example 4 4
            //change query to slice the first 5 elements
            var numQueryFirstFive = (from num in numbers //iterate through the numbers list
                                     select num).Take(5); //select the first 5 numbers
            Console.WriteLine("Result of the LINQ query expression for the first 5 numbers");
            foreach (var num in numQueryFirstFive) //iterate through the results of the query
            {
                Console.WriteLine(num); //print each of the first 5 numbers
            }
            //method syntax of the above LINQ query
            var numQueryFirstFiveMethod = numbers.Take(5);
            Console.WriteLine("Result of the LINQ method syntax for the first 5 numbers");
            foreach (var num in numQueryFirstFiveMethod) //iterate through the results of the method syntax query
            {
                Console.WriteLine(num); //print each of the first 5 numbers
            }

        }
    }
}
