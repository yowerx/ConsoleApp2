using System;
using System.Collections.Generic;
using System;

namespace Laba13Simple
{
    public class BankTransfer : PaymentMethod, IPayable
    {
        public string Bik { get; set; }
        public string Account { get; set; }

        public BankTransfer(string name, string bik, string account) : base(name)
        {
            Bik = bik;
            Account = account;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Банк перевод (БИК {Bik}): оплачено {amount} руб.");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"  БИК: {Bik}, Счёт: {Account}");
        }
    }
}