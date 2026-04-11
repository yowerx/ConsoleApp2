using System;
using System.Collections.Generic;
using System;

namespace Lab3_Variant13
namespace Laba13Simple
{
    public class BankTransfer : PaymentMethod, IPayable
    {
        public string BIC { get; set; }
        public string AccountNumber { get; set; }
        public string Bik { get; set; }
        public string Account { get; set; }

        public BankTransfer(string bic, string accountNumber) : base("Банковский перевод")
        public BankTransfer(string name, string bik, string account) : base(name)
        {
            BIC = bic;
            AccountNumber = accountNumber;
        }

        public void ProcessPayment(decimal sum)
        {
            Console.WriteLine($"Оплата банковским переводом на сумму {sum:C}");
            Console.WriteLine($"БИК: {BIC}");
            Console.WriteLine($"Номер счета: {AccountNumber}");
            Console.WriteLine("Статус: Оплата прошла успешно");
            Console.WriteLine();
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