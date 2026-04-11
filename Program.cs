using System;

namespace Lab3_Variant13
{
    class Program
    {
        static void Main(string[] args)
        {
            PaymentProcessor<CreditCard> cardProcessor = new PaymentProcessor<CreditCard>();

            cardProcessor.AddPaymentMethod(new CreditCard("1234567890123456", "123"));
            cardProcessor.AddPaymentMethod(new CreditCard("9876543210987654", "456"));

            cardProcessor.PrintPaymentMethods();


            var foundCard = cardProcessor.FindByName("Кредитная карта");
            if (foundCard != null)
            {
                Console.WriteLine($"Найден метод оплаты: {foundCard.Name}");
                Console.WriteLine($"Номер карты: {foundCard.CardNumber}");
                Console.WriteLine();
            }

            PaymentMethod[] methods = new PaymentMethod[]
            {
                new CreditCard("1111222233334444", "789"),
                new DigitalWallet("+7-999-123-45-67"),
                new BankTransfer("044525225", "40817810987654321012")
            };

            foreach (var method in methods)
            {
                if (method is IPayable payable)
                {
                    payable.ProcessPayment(2500.75m);
                }
            }
        }
    }
}