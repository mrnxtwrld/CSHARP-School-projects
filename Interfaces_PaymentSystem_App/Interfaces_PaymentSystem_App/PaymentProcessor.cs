using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_PaymentSystem_App
{
    class PaymentProcessor
    {
        private readonly IPayment _paymentmethod;

        public PaymentProcessor(IPayment paymentmethod)
        {
            _paymentmethod = paymentmethod;
        }

        //declare a private field (_paymentmethod of type IPayment
        //readonly modifier ensure that the field can only be assigned
        //this would occur in the constructor
    }
}
