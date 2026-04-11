using System;

namespace Laba13Simple
{
    public abstract class PaymentMethod
    {
        public string Name { get; set; }

        public PaymentMethod(string name)
        {
            Name = name;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Способ оплаты: {Name}");
        }

        public static bool operator ==(PaymentMethod a, PaymentMethod b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.Name == b.Name;
        }

        public static bool operator !=(PaymentMethod a, PaymentMethod b)
        {
            return !(a == b);
        }

    }
}