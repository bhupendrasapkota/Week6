using System;

namespace DelegateExample
{
    public delegate int Calculate(int a, int b);

    public delegate double DiscountStrategy(double price);

    class Program
    {
        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Subtract(int a, int b)
        {
            return a - b;
        }

        static double FestivalDiscount(double price)
        {
            return price * 0.8;
        }

        static double SeasonalDiscount(double price)
        {
            return price * 0.9;
        }

        static double NoDiscount(double price)
        {
            return price;
        }

        static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }

        static void Main(string[] args)
        {
            Calculate calcAdd = Add;
            Calculate calcSubtract = Subtract;

            int sum = calcAdd(10, 5);
            int difference = calcSubtract(10, 5);

            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + difference);

            Console.WriteLine("\n--- Discount Strategy ---");

            double originalPrice = 1000;

            double festivalPrice = CalculateFinalPrice(originalPrice, FestivalDiscount);
            double seasonalPrice = CalculateFinalPrice(originalPrice, SeasonalDiscount);
            double noDiscountPrice = CalculateFinalPrice(originalPrice, NoDiscount);

            Console.WriteLine($"Original Price: {originalPrice}");
            Console.WriteLine($"Festival Discount Price: {festivalPrice}");
            Console.WriteLine($"Seasonal Discount Price: {seasonalPrice}");
            Console.WriteLine($"No Discount Price: {noDiscountPrice}");

            double lambdaDiscountPrice = CalculateFinalPrice(originalPrice, price => price * 0.7);
            Console.WriteLine($"Lambda 30% Discount Price: {lambdaDiscountPrice}");
        }
    }
}