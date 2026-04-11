using System;

namespace Laba13Simple
{
    public class CreditCard : PaymentMethod, IPayable
    {
        public string CardNumber { get; set; }
        public string Cvv { get; set; }

        public CreditCard(string name, string cardNumber, string cvv) : base(name)
        {
            CardNumber = cardNumber;
            Cvv = cvv;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Кредитка {CardNumber}: оплачено {amount} руб.");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"  Номер: {CardNumber}, CVV: {Cvv}");
        }
    }
}