using System;
using System.Linq;

namespace Prac6
{
    internal class Task2
    {
        static void FindMinMax(out int min, out int max, params int[] numbers)
        {
            if (numbers.Length == 0)
            {
                min = int.MaxValue;
                max = int.MinValue;
            }
            else
            {
                min = numbers.Min();
                max = numbers.Max();
            }
        }

        static void Main0()
        {
            Console.Write("Введите числа через пробел: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');
            int[] numbers = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                numbers[i] = int.Parse(parts[i]);
            }

            FindMinMax(out int min, out int max, numbers);
            Console.WriteLine($"Минимум: {min}, максимум: {max}");

            FindMinMax(out min, out max, 3, 7, 2, 9, 1);
            Console.WriteLine($"Минимум: {min}, максимум: {max}");
        }
    }
}

