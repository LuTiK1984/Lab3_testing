using System;

namespace Lab3
{
    class Task1_LeapYear
    {
        static void Main(string[] args)
        {
            Console.Write("Введите год N: ");
            int N = int.Parse(Console.ReadLine());  // 1

            bool isLeap;                             

            if (N % 400 == 0)                       // 2
            {
                isLeap = true;                       // 3
            }
            else if (N % 100 == 0)                  // 4
            {
                isLeap = false;                      // 5
            }
            else if (N % 4 == 0)                    // 6
            {
                isLeap = true;                       // 7
            }
            else
            {
                isLeap = false;                      // 8
            }

            if (isLeap)                              // 9
                Console.WriteLine($"Год {N} является високосным.");   // 10
            else
                Console.WriteLine($"Год {N} не является високосным."); // 11
        }
    }
}