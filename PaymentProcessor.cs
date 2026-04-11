using System;
using System.Collections.Generic;

namespace Laba13Simple
{
    public class PaymentProcessor<T> where T : IPayable
    {
        public List<T> Items { get; private set; } = new List<T>();

        public static PaymentProcessor<T> operator +(PaymentProcessor<T> processor, T item)
        {
            processor.Items.Add(item);
            return processor;
        }

        public static PaymentProcessor<T> operator -(PaymentProcessor<T> processor, T item)
        {
            processor.Items.Remove(item);
            return processor;
        }

        public void PayAll(decimal amount)
        {
            foreach (var item in Items)
                item.Pay(amount);
        }

        public void ShowAll()
        {
            Console.WriteLine($"Всего способов: {Items.Count}");
            foreach (var item in Items)
            {
                if (item is PaymentMethod pm)
                    pm.ShowInfo();
            }
        }
    }
}