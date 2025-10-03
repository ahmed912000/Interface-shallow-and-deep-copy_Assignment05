using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question04
{
    internal class StripePayment: IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Stripe");
        }
    }
    
}
