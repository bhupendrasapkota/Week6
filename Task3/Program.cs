using System;

namespace FuncDelegateExample
{
    class Program
    {
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }

        static void Main(string[] args)
        {
            int[] numbers = { 3, 4, 7, 12, 15, 20, 9, 8 };

            Console.WriteLine("Even numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers greater than 10:");
            ProcessNumbers(numbers, n => n > 10);
        }
    }
}