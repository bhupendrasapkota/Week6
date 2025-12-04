using System;
using System.Collections.Generic;
using System.Linq;

namespace TravelBookingSummary
{
    class Booking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Booking> bookings = new List<Booking>
            {
                new Booking { CustomerName = "Ram", Destination = "Damak", Price = 15000, DurationInDay = 7, IsInternational = true },
                new Booking { CustomerName = "Hari", Destination = "Argakhachi", Price = 8000, DurationInDay = 3, IsInternational = false },
                new Booking { CustomerName = "Sita", Destination = "Urlabari", Price = 12000, DurationInDay = 5, IsInternational = true },
                new Booking { CustomerName = "Rohan", Destination = "Itahari", Price = 5000, DurationInDay = 2, IsInternational = false },
                new Booking { CustomerName = "Sohail", Destination = "Dharan", Price = 11000, DurationInDay = 6, IsInternational = true }
            };

            var filteredTours = bookings
                                .Where(b => b.Price > 10000 && b.DurationInDay > 4);

            var summaryList = filteredTours
                                .Select(b => new
                                {
                                    CustomName = b.CustomerName,
                                    b.Destination,
                                    Category = b.IsInternational ? "International" : "Domestic",
                                    b.Price
                                })
                                .OrderBy(b => b.Category)
                                .ThenBy(b => b.Price)
                                .ToList();

            Console.WriteLine("=== Travel Booking Summary Report ===\n");
            foreach (var tour in summaryList)
            {
                Console.WriteLine($"Customer: {tour.CustomName}");
                Console.WriteLine($"Destination: {tour.Destination}");
                Console.WriteLine($"Category: {tour.Category}");
                Console.WriteLine($"Price: Rs. {tour.Price}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}