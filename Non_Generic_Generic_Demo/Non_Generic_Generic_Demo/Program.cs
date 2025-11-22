using System.Collections;

namespace Non_Generic_Generic_Demo
{
    public class Program
    {
        static void Main(string[] args)
        {
            //example of non generic collection
            //syntax: ArrayList nameOfArrayList = new ArrayList();
            ArrayList arrayList = new ArrayList();//dynamic array & can hold any data type

            //adding elements to the arrayList
            arrayList.Add("Apple");
            arrayList.Add("Peach");
            arrayList.Add("Orange");

            //access element within the arraylist
            Console.WriteLine("Array list elements: ");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Remove an element from the list");
            arrayList.Remove("Apple");

            //access elements within the arrayList
            Console.WriteLine("Array list elements: ");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }

            //hashtable - a collection of key-value pairs
            //each key is unique 
            //syntax: Hashtable hasName= new Hashtable();

            //create a hashtable for employess
            Hashtable employees = new Hashtable();

            //add in the key-value pairs
            //syntax: hashName.Add(key, value);
            employees.Add(101, "Alice");
            employees.Add(102, "Bob");
            employees.Add(103, "Joe");

            //accessing values
            Console.WriteLine($"Employee 101: {employees[101]}");

            //check if key exists
            if (employees.ContainsKey(102))
            {
                Console.WriteLine("Employee 102 exists!");
            }
        }
    }
}
/* collections in c#
 * two types of collections
 * 1. non-generic
 * stores elements as object type
 * this means they can hold any data-type
 * Boxing & UnBoxing issues related to value types & references types 
 * increased memory usage
 * e.g. Arraylist is non-generic collection
 * there is no type-safety (can store mixed datatypes)
 * a lot is slower in performance (boxing/unboxing issue)
 * less clear readability >>> typecasting
 * more error prone
*/