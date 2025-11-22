using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery_App_Abstract_Interfac
{
    //defines a contract that any implementation class must follow
    interface ITrackable
    {
        //this method must be implemented by any class that  adopts this interface
        void TrackLOcation();
        //track delivery location, to be implemented by the concrete classes
    }
}
