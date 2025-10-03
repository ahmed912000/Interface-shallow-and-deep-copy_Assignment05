using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question04
{
    internal class OrderService
    {
        private readonly IPayment _paymentMethod;
        public OrderService(IPayment paymentMethod)
        {
            _paymentMethod = paymentMethod;
        }
        public void PlaceOrder(decimal amount)
        {
            Console.WriteLine("Order placed.");
            _paymentMethod.Pay(amount);
        }
    }
}
