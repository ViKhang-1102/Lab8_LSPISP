using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaypalPayment: IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            // Logic to process PayPal payment
            Console.WriteLine($"Processing PayPal payment of {amount}");
        }
    }
}
