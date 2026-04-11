using System;

namespace Lab3_Variant13
{
    public abstract class PaymentMethod
    {
        public string Name { get; set; }

        public PaymentMethod(string name)
        {
            Name = name;
        }
    }
}