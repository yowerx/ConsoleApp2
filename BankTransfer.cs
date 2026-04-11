using System;

namespace Lab3_Variant13
{
    public class BankTransfer : PaymentMethod, IPayable
    {
        public string BIC { get; set; }
        public string AccountNumber { get; set; }

        public BankTransfer(string bic, string accountNumber) : base("Банковский перевод")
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
        }
    }
}