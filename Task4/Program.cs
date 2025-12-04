using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQExample
{
    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squaredNumbers = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Squared Numbers:");
            foreach (var sq in squaredNumbers)
            {
                Console.WriteLine(sq);
            }

            List<Book> books = new List<Book>
            {
                new Book { Title = "C# in Depth", Price = 1300 },
                new Book { Title = "ASP.NET Core", Price = 1000 },
                new Book { Title = "LINQ Essentials", Price = 2000 },
                new Book { Title = "Programming Basics", Price = 3000 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000).ToList();

            Console.WriteLine("\nPremium Books (Price > 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            List<Student> students = new List<Student>
            {
                new Student { Name = "Ram" },
                new Student { Name = "Hari" },
                new Student { Name = "Sita" },
                new Student { Name = "Rohan" },
                new Student { Name = "Sohail" }
            };

            var sortedStudents = students.OrderBy(s => s.Name).ToList();

            Console.WriteLine("\nStudents Sorted Alphabetically:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }
        }
    }
}