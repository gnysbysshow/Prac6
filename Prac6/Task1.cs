using System;

namespace Prac6
{
    internal class Task1
    {
        static void Swap(ref int a, ref int b)
        {
            int c = a;
            a = b;
            b = c;
        }

        static void Divide(int dividend, int divisor, out int quotient, out int remainder)
        {
            quotient = dividend / divisor;
            remainder = dividend % divisor;
        }

        static void Main0()
        {
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine($"До обмена: a = {a}, b = {b}");

            Swap(ref a, ref b);

            Console.WriteLine($"После обмена: a = {a}, b = {b}");

            Console.Write("\nВведите делимое: ");
            int dividend = int.Parse(Console.ReadLine());
            Console.Write("Введите делитель: ");
            int divisor = int.Parse(Console.ReadLine());

            Divide(dividend, divisor, out int quotient, out int remainder);

            Console.WriteLine($"Частное: {quotient}, остаток: {remainder}");
        }
    }
}

