using System;

namespace Laba2_Variant14
{
    public class BankTransfer : PaymentMethod, IPayable
    {
        private string bik;
        private string accountNumber;

        public string BIK
        {
            get { return bik; }
            set { bik = value; }
        }

        public string AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        public BankTransfer(string name, string bik1, string accountNumber1) : base(name)
        {
            bik = bik1;
            accountNumber = accountNumber1;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Банковский перевод (БИК: {BIK}, Счет: {AccountNumber}) на сумму {sum} руб.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"БИК: {BIK}, Счет: {AccountNumber}");
        }
    }
}