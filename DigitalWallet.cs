using System;

namespace Lab3_Variant13
namespace Laba13Simple
{
    public class DigitalWallet : PaymentMethod, IPayable
    {
        public string PhoneNumber { get; set; }
        public string Phone { get; set; }

        public DigitalWallet(string phoneNumber) : base("Электронный кошелек")
        public DigitalWallet(string name, string phone) : base(name)
        {
            PhoneNumber = phoneNumber;
            Phone = phone;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Оплата с электронного кошелька на сумму {sum:C}");
            Console.WriteLine($"Номер телефона: {PhoneNumber}");
            Console.WriteLine("Статус: Оплата прошла успешно");
            Console.WriteLine();
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Кошелёк ({Phone}): оплачено {amount} руб.");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"  Телефон: {Phone}");
        }
    }
}