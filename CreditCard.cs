

namespace ConsoleApp2
{
	internal class CreditCard
	{
		private int cardNumber;
		private string name;
		public int validityPeriod;
		private int CVV;
		public int cardBalance;
		public int creditLimit;
		public int Card
		{
			get { return cardNumber; }
			set { cardNumber = value; }
		}
		public string Name
		{
			get { return name; }
			set { name = value; }
		}	
		public int cvv
		{
			get { return CVV; }
			set { CVV = value;}
		}

		public void Pay(int price, string person)
		{
			if (person == name)
			{
				if (cardBalance - price >= 0)
				{
					cardBalance -= price;
					Console.WriteLine($"Покупка прошла успешно! Текущий баланс карты {cardBalance} рублей");
				}
				else
				{
					Console.WriteLine("Недостаточно средств");
				}
			} else
			{
				Console.WriteLine("Имя покупателя не совпадает с именем держателя карты");
			}
		}

		 public void addMoney(int money, int cardnum, int c)
		{
			if (cardnum == Card && c == cvv)
			{
				cardBalance += money;
				Console.WriteLine($"Пополнение прошло успешно! Сейчас на карте {cardBalance} рублей");
			} else
			{
				Console.WriteLine("Ошибка! Неверный номер карты или CVV");
			}
		}
		

		public void availableMoney()
		{
			Console.WriteLine($"Текущий баланс карты {cardBalance} рублей");
		}
	}
}
