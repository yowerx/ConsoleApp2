using System;

namespace Lab3_Variant13
{
    public class CreditCard : PaymentMethod, IPayable
    {
        public string CardNumber { get; set; }
        public string CVV { get; set; }

        public CreditCard(string cardNumber, string cvv) : base("Кредитная карта")
        {
            CardNumber = cardNumber;
            CVV = cvv;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Оплата кредитной картой на сумму {sum:C}");
            Console.WriteLine($"Номер карты: {CardNumber}");
            Console.WriteLine($"CVV: {CVV}");
            Console.WriteLine("Статус: Оплата прошла успешно");
            Console.WriteLine();
        }
    }
}