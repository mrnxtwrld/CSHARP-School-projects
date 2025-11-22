using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery_App_Abstract_Interfac
{
    class Drone : Delivery, ITrackable
    {
        public Drone(string orderID, string destination) : base(orderID, destination)
        {
        }
        public override void Deliver()
        {
            Console.WriteLine($"A delivery being done via a drone: {OrderID} TO {Destination}");
        }
        public void TrackLOcation()
        {
            Console.WriteLine($"Tracking: Drone delivery for {OrderID} is en route!");
        }
    }
}
