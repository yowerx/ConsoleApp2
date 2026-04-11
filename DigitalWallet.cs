using System;

namespace Laba13Simple
{
    public class DigitalWallet : PaymentMethod, IPayable
    {
        public string Phone { get; set; }

        public DigitalWallet(string name, string phone) : base(name)
        {
            Phone = phone;
        }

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