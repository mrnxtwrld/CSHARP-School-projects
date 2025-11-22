using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Generics_Demo
{
    //define MyGenericClass
    //accesssSpecifier ClassName{}
    public class MyGenericClass<T>
    {//this class wills erve as aplaceholder for parameter T
        //define an array of type T to hold items
        private T[] items = new T[10];
        private int count = 0;
        public void AddItem(T item)
        {
            if (count < items.Length)
            {
                items
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //create an nstance of the generic collection list
            List<string> names = new List<string>();
            names.Add("a");
            names.Add("b");
            names.Add("c");
            names.Add("d");

            //create an instance of the generic class with int type
            //Classname<data-type> name of GenericCollection = new MyGenericCollection
            MyGenericClass
        }
    }
}
// collections - generics
/*allows you to define classes, interface & methods with a placeholder for datatype
 * it will make use of type T 
 * it makes your code flexiable, reuseable, type-safe
 * generic class has a type parameter:<T>
 * this act as your place holder for a real datatype
 * 
 * list : collection type that allows for you  to store elements of a specified type in seq order
 * use: Systems 
 
 
 
 
 */
