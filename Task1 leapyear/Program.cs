using System;

namespace Lab3
{
    class Task1_LeapYear
    {
        static void Main(string[] args)
        {
            Console.Write("Введите год N: ");
            int N = int.Parse(Console.ReadLine());  // 1

            bool isLeap;                             // 2

            if (N % 400 == 0)                       // 3
            {
                isLeap = true;                       // 4
            }
            else if (N % 100 == 0)                  // 5
            {
                isLeap = false;                      // 6
            }
            else if (N % 4 == 0)                    // 7
            {
                isLeap = true;                       // 8
            }
            else
            {
                isLeap = false;                      // 9
            }

            if (isLeap)                              // 10
                Console.WriteLine($"Год {N} является високосным.");   // 11
            else
                Console.WriteLine($"Год {N} не является високосным."); // 12
        }
    }
}