using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery_App_Abstract_Interfac
{
    class Bike : Delivery ,ITrackable
    {
        public Bike(string orderID, string destination) : base(orderID, destination)
        {
        }
        public override void Deliver()
        {
            Console.WriteLine($"A delivery being done via a bike: {OrderID} TO {Destination}");
        }
        public void TrackLOcation()
        {
            Console.WriteLine($"Tracking: Bike delivery for {OrderID} is en route!");

        }
    }
}
