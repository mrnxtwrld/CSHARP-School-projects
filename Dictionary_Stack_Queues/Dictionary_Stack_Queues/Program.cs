namespace Dictionary_Stack_Queues
{
     class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> stock = new Dictionary<string, int>();
            stock.Add("apple", 4);
            stock.Add("orange", 6);
            stock.Add("kiwi", 7);

            //calcualte the total number of fruits stored in dictionary 
            //make use of a for-each loop

            int total = 0;
            foreach (KeyValuePair<string, int> pair in stock)
            {
                total += pair.Value;
                Console.WriteLine("Total number of fruits: {0}", total);
            }
            //if in a key exists in a dictionary
            if(stock.ContainsKey("apple"))
            {
                Console.WriteLine("Yes, there are apples in the dictionary!");
            }
            else 
            {
                Console.WriteLine("No , there are no grapes in the dictionary!");
            }
            Stack<int> stack = new Stack<int>();
            {
                stack.Push(1);
                 stack.Push(2);
                 stack.Push(3);
                 stack.Push(4);
                 stack.Push(5);

                //check to see if the last element is at the top of the stack due to LIFO
                int topElement = stack.Peek();
                Console.WriteLine("the top element is " + topElement);

                stack.Pop();
                int newStack = stack.Peek();
                Console.WriteLine("the new top element is " + newStack);

                //create a queue
                Queue<string> queue = new Queue<string>();
                queue.Enqueue("hello");
                queue.Enqueue("welcome");
                queue.Enqueue("hi");

                void PrintQueue(Queue<string> q)
                {
                    Console.WriteLine("Current Queue:");
                    foreach (var item in q)
                    { Console.WriteLine(item); }
                    Console.WriteLine();
                }
                //Print Queue - original values
                PrintQueue(queue);


            }

        }
    }
}
/*Dictionary:Stores key-values pairs
 * part of the built-in collections
 * Syntax: Dictionary<dataType (Key), dataType
 * 
 * the below allows for a Dictionary to store some key-value pairs
 * using System.Security.AccessControl;
 * dictionaryName[key]: key to behave as an index ,Access to data is done via the index
 */
/*Stack: Last-in-First Out (LIFO)
 * Common Operations:
 * Push - to add an element
 * Pop- 
