using System;

namespace Laba13Simple
{
    public static class PayableExtensions
    {
        public static void PayWithCommission(this IPayable payable, decimal amount, double percent)
        {
            decimal commission = amount * (decimal)(percent / 100);
            decimal total = amount + commission;
            Console.WriteLine($"Комиссия {percent}% = {commission} руб.");
            payable.Pay(total);
        }
    }
}