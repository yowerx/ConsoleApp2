using ConsoleApp2;

CreditCard MaySmith = new CreditCard()
{
	Card = 1241242412,
	Name = "May Smith",
	cvv = 555,
	validityPeriod = 10202026,
	cardBalance = 10000,
	creditLimit = 1000
};

Console.WriteLine($"Ваше имя {MaySmith.Name} ");
Console.WriteLine($"Ваш номер карты {MaySmith.Card} ");
Console.WriteLine($"CVV {MaySmith.cvv} ");
Console.WriteLine($"Период действия {MaySmith.validityPeriod} ");
Console.WriteLine($"Баланс карты {MaySmith.cardBalance} ");
Console.WriteLine($"Лимит кредита {MaySmith.creditLimit} ");

Console.WriteLine("------------------------------------------ ");

MaySmith.Pay(4567, "May Smittth");
MaySmith.addMoney(24141, 124124241, 555);
MaySmith.availableMoney();