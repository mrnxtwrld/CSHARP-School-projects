using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_PaymentSystem_App
{
    class CryptoPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid ${amount:F2} using CryptoPayment.");
           //F2 - fixed point number set to deciml places
            //useful for currency / financial values
            //if amount = 10.5 >>> print on screen will be 10.50
            

        }
    }
}
