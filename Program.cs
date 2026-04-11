using Laba13Simple;
using System;

namespace Laba13Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            
            PaymentMethod a = new CreditCard("Тинькофф", "1234", "111");
            PaymentMethod b = new DigitalWallet("Тинькофф", "+79991234567");
            PaymentMethod c = new BankTransfer("Сбер", "044525225", "40817");

            Console.WriteLine("--- Сравнение по названию ---");
            Console.WriteLine($"a == b : {a == b}  (Тинькофф == Тинькофф)");
            Console.WriteLine($"a == c : {a == c}  (Тинькофф == Сбер)");
            Console.WriteLine($"a != c : {a != c}\n");

            PaymentProcessor<IPayable> proc = new PaymentProcessor<IPayable>();

            var card = new CreditCard("Карта Мир", "5555", "222");
            var wallet = new DigitalWallet("ЮMoney", "+79998887766");
            var transfer = new BankTransfer("Зарплата", "123456789", "40817810");

            proc = proc + card;
            proc = proc + wallet;
            proc = proc + transfer;

            Console.WriteLine(" После добавления ");
            proc.ShowAll();

            proc = proc - wallet;
            Console.WriteLine("\nПосле удаления кошелька");
            proc.ShowAll();


            Console.WriteLine("\nМетод расширения (комиссия)");
            card.PayWithCommission(1000m, 2.5);
            transfer.PayWithCommission(2000m, 1.0);

            Console.WriteLine("\nПолиморфизм (массив IPayable)");
            IPayable[] payments = {
                new CreditCard("Альфа", "7777", "333"),
                new DigitalWallet("WebMoney", "+79111234567"),
                new BankTransfer("ВТБ", "987654321", "40817987654321")
            };

            foreach (var p in payments)
                p.Pay(300m);

        }
    }
}