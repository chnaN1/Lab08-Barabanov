using System;
using System.Linq;

namespace Lab08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Цикл-счётчик:");

            int lesson = 5;
            while (lesson >= 1)
            {
                Console.WriteLine($"Урок {lesson}");
                lesson--;
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Цикл с ограничителем:");

            int marksCount = 0;
            Console.Write("Введите оценку (-1 — завершить): ");
            int mark = int.Parse(Console.ReadLine() ?? "");

            while (mark != -1)
            {
                marksCount++;

                Console.Write("Введите оценку (-1 — завершить): ");
                mark = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Введено оценок: {marksCount}");
            Console.WriteLine();
        }
    }
}
