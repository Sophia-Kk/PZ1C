using System;

namespace CounterApp
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Counter counter = new Counter(0, 10, 2);
            counter.Increment();
            counter.Increment();
            Console.WriteLine("Лічильник: " + counter);
            counter.Decrement();
            Console.WriteLine("Поточне значення: " + counter.Current);
        }
    }
}
