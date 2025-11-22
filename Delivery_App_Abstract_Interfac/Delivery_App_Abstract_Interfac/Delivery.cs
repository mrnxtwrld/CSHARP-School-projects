using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery_App_Abstract_Interfac
{
    //abstract class representing a general delivery
    abstract class Delivery
    {
        

        //properties to store order details
        public string OrderID { get; private set; }
        public string Destination { get; private set; }
        //constructor to initialize order details
        public Delivery(string orderID, string destination)
        {
            OrderID = orderID;
            Destination = destination;
        }
        //abstract method - Deliver()
        public abstract void Deliver();
        //concrete method - PrintOrderDetails()
        public void PrintOrderDetails()
        {
            Console.WriteLine($"\nOrder {OrderID} is headed to {Destination}.");
        }
    }
}
