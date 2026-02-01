using System;
using System.Collections.Generic;
using System.Linq;

namespace _24_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string>
            {
                "apple", "hi", "banana", "cat", "blue", "sun"
            };

            // Завдання 5

            var task5 = words
                .Select(w => w + "!!!");

            Console.WriteLine("Завдання 5:");
            foreach (var w in task5)
                Console.WriteLine(w);
            Console.WriteLine();

            // Завдання 6

            char symbol = 'a';

            var task6 = words
                .Where(w => w.Contains(symbol));

            Console.WriteLine("Завдання 6:");
            foreach (var w in task6)
                Console.WriteLine(w);
            Console.WriteLine();

            // Завдання 7
            var task7 = words
                .GroupBy(w => w.Length)
                .OrderBy(g => g.Key);

            Console.WriteLine("Завдання 7:");
            foreach (var group in task7)
            {
                Console.Write($"Довжина {group.Key}: ");
                foreach (var item in group)
                    Console.Write(item + " ");
                Console.WriteLine();
            }
        }
    }
}