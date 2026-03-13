using System;
using System.Linq;

namespace Prac6
{
    internal class Task3
    {
        static void FillRandom(int[] array, int min, int max)
        {
            Random rand = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(min, max);
            }
        }
        static int CountEven(int[] array, int index = 0)
        {
            if (index == array.Length)
                return 0;

            int count = (array[index] % 2 == 0) ? 1 : 0;
            return count + CountEven(array, index + 1);
        }

        static void PrintArray(params int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
                if (i < array.Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
        }



        static void Main()
        {
            int[] array = new int[10];
            FillRandom(array, 1, 100);

            Console.Write("Сгенерированный массив: ");
            PrintArray(array);

            int evenCount = CountEven(array);
            Console.WriteLine($"Количество чётных: {evenCount}");

            Console.Write("\nВведите дополнительные числа через пробел: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');

            int[] newNumbers = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                newNumbers[i] = int.Parse(parts[i]);
            }

            int oldLength = array.Length;
            Array.Resize(ref array, array.Length + newNumbers.Length);

            for (int i = 0; i < newNumbers.Length; i++)
            {
                array[oldLength + i] = newNumbers[i];
            }

            Console.Write("Массив после добавления: ");
            PrintArray(array);

            evenCount = CountEven(array);
            Console.WriteLine($"Количество чётных: {evenCount}");
        }
    }
}