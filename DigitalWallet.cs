using System;

namespace Lab3_Variant13
{
    public class DigitalWallet : PaymentMethod, IPayable
    {
        public string PhoneNumber { get; set; }

        public DigitalWallet(string phoneNumber) : base("Электронный кошелек")
        {
            PhoneNumber = phoneNumber;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Оплата с электронного кошелька на сумму {sum:C}");
            Console.WriteLine($"Номер телефона: {PhoneNumber}");
            Console.WriteLine("Статус: Оплата прошла успешно");
            Console.WriteLine();
        }
    }
}