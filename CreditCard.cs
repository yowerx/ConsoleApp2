using System;

namespace Laba2_Variant14
{
	public class CreditCard : PaymentMethod, IPayable
	{
		private string cardNumber;
		private string cvv;

		public string CardNumber
		{
			get { return cardNumber; }
			set { cardNumber = value; }
		}

		public string CVV
		{
			get { return cvv; }
			set { cvv = value; }
		}

		public CreditCard(string name, string cardNumber1, string cvv1) : base(name)
		{
			cardNumber = cardNumber1;
			cvv = cvv1;
		}

		public void ProcessPayment(decimal sum)
		{
			Console.WriteLine($"Оплата кредитной картой {CardNumber} на сумму {sum} руб. (CVV: {CVV})");
		}

		public override void DisplayInfo()
		{
			base.DisplayInfo();
			Console.WriteLine($"Номер карты: {CardNumber}, CVV: {CVV}");
		}
	}
}