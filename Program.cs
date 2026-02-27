using ConsoleApp2;
using Laba2_Variant14;
using System;

IPayable[] payments = new IPayable[]
{
	 new CreditCard("Кредитная карта", "1234567890123456", "123"),
	 new DigitalWallet("Виртуальный кошелёк", "+79991234567"),
	 new BankTransfer("Банковский перевод", "044525225", "40817810000000000001")
};

Console.WriteLine("\nОбработка платежей через массив IPayable[]");
foreach (IPayable payment in payments)
{
	payment.ProcessPayment(1500.50m);
	Console.WriteLine();
}