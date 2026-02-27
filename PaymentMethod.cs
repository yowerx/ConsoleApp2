using System;

namespace Laba2_Variant14
{
    public class PaymentMethod
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public PaymentMethod(string name1)
        {
            name = name1;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Способ оплаты: {Name}");
        }
    }
}