using System;
using System.Collections.Generic;

namespace Lab3_Variant13
{
    public class PaymentProcessor<T> where T : PaymentMethod, IPayable
    {
        public List<T> paymentMethods = new List<T>();

        public static int TotalPaymentMethods { get; set; }

        public void AddPaymentMethod(T method)
        {
            paymentMethods.Add(method);
            TotalPaymentMethods++;
            Console.WriteLine($"Добавлен способ оплаты: {method.Name}");
        }

        public T FindByName(string name)
        {
            return paymentMethods.Find(m => m.Name == name);
        }

        public void PrintPaymentMethods()
        {
            Console.WriteLine("\n Список всех способов оплаты");
            foreach (var method in paymentMethods)
            {
                Console.WriteLine($"- {method.Name}");
            }
            Console.WriteLine($"Всего способов оплаты: {TotalPaymentMethods}\n");
        }
    }
}