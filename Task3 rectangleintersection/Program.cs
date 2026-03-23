using System;

namespace Lab3
{
    class Task3_RectangleIntersection
    {
        static void Main(string[] args)
        {
            // Прямоугольник 1: задаётся двумя противоположными углами
            Console.WriteLine("Прямоугольник 1:");
            Console.Write("  x1, y1 (первый угол): ");
            string[] p1 = Console.ReadLine().Split();
            double x1 = double.Parse(p1[0]);                  // 1
            double y1 = double.Parse(p1[1]);                  // 2

            Console.Write("  x2, y2 (противоположный угол): ");
            string[] p2 = Console.ReadLine().Split();
            double x2 = double.Parse(p2[0]);                  // 3
            double y2 = double.Parse(p2[1]);                  // 4

            // Прямоугольник 2
            Console.WriteLine("Прямоугольник 2:");
            Console.Write("  x3, y3 (первый угол): ");
            string[] p3 = Console.ReadLine().Split();
            double x3 = double.Parse(p3[0]);                  // 5
            double y3 = double.Parse(p3[1]);                  // 6

            Console.Write("  x4, y4 (противоположный угол): ");
            string[] p4 = Console.ReadLine().Split();
            double x4 = double.Parse(p4[0]);                  // 7
            double y4 = double.Parse(p4[1]);                  // 8

            // Нормализуем координаты (minX, maxX, minY, maxY)
            double r1x1 = Math.Min(x1, x2);                   // 9
            double r1x2 = Math.Max(x1, x2);                   // 10
            double r1y1 = Math.Min(y1, y2);                   // 11
            double r1y2 = Math.Max(y1, y2);                   // 12

            double r2x1 = Math.Min(x3, x4);                   // 13
            double r2x2 = Math.Max(x3, x4);                   // 14
            double r2y1 = Math.Min(y3, y4);                   // 15
            double r2y2 = Math.Max(y3, y4);                   // 16

            // Вычисляем пересечение
            double interX1 = Math.Max(r1x1, r2x1);            // 17
            double interX2 = Math.Min(r1x2, r2x2);            // 18
            double interY1 = Math.Max(r1y1, r2y1);            // 19
            double interY2 = Math.Min(r1y2, r2y2);            // 20

            if (interX1 < interX2 && interY1 < interY2)       // 21
            {
                Console.WriteLine("Прямоугольники пересекаются.");  // 22
                Console.WriteLine("Область пересечения (прямоугольник):");  // 23
                Console.WriteLine($"  Нижний левый угол:  ({interX1}, {interY1})");  // 24
                Console.WriteLine($"  Верхний правый угол: ({interX2}, {interY2})"); // 25
            }
            else                                               // 26
            {
                Console.WriteLine("Прямоугольники не пересекаются."); // 27
            }
        }
    }
}