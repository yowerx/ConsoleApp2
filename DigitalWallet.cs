using System;

namespace Laba2_Variant14
{
    public class DigitalWallet : PaymentMethod, IPayable
    {
        private string phoneNumber;

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public DigitalWallet(string name, string phoneNumber1) : base(name)
        {
            phoneNumber = phoneNumber1;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Оплата с цифрового кошелька (телефон: {PhoneNumber}) на сумму {sum} руб.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Номер телефона: {PhoneNumber}");
        }
    }
}