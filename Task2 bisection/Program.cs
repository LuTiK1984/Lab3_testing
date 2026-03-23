using System;

namespace Lab3
{
    class Task2_BisectionMethod
    {
        // Функция f(x)
        static double F(double x)
        {
            return x * x * x - x - 2; // пример: x^3 - x - 2 = 0
        }

        static void Main(string[] args)
        {
            Console.Write("Введите левую границу отрезка a: ");
            double a = double.Parse(Console.ReadLine());       // 1

            Console.Write("Введите правую границу отрезка b: ");
            double b = double.Parse(Console.ReadLine());       // 2

            Console.Write("Введите точность e: ");
            double e = double.Parse(Console.ReadLine());       // 3

            if (F(a) * F(b) > 0)                              // 4
            {
                Console.WriteLine("На данном отрезке нет корня (f(a) и f(b) одного знака)."); // 5
                return;                                        // 6
            }

            double mid;                                        // 7

            while ((b - a) > e)                               // 8
            {
                mid = (a + b) / 2.0;                          // 9

                if (F(a) * F(mid) <= 0)                       // 10
                    b = mid;                                   // 11
                else
                    a = mid;                                   // 12
            }

            mid = (a + b) / 2.0;                              // 13
            Console.WriteLine($"Корень уравнения: x = {mid:F10}"); // 14
        }
    }
}