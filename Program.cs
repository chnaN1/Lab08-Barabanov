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

            Console.WriteLine("Шаг 3. Накопление суммы:");

            int sum = 0;
            int maxMark = 0;
            int count = 0;

            Console.Write("Введите оценку (-1 — завершить): ");
            int currentMark = int.Parse(Console.ReadLine() ?? "");

            while (currentMark != -1)
            {
                sum += currentMark;
                count++;

                if (currentMark > maxMark)
                {
                    maxMark = currentMark;
                }

                Console.Write("Введите оценку (-1 — завершить): ");
                currentMark = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Сумма оценок: {sum}");
            Console.WriteLine($"Количество оценок: {count}");
            Console.WriteLine($"Наибольшая оценка: {maxMark}");
            Console.WriteLine();

            Console.WriteLine("Шаг 4. Бесконечный цикл и break:");

            string password = "1234";
            int failedAttempts = 0;

            while (true)
            {
                Console.Write("Введите пароль: ");
                string input = (Console.ReadLine() ?? "").Trim();

                if (input == password)
                {
                    Console.WriteLine("Вход выполнен");
                    break;
                }

                failedAttempts++;
                Console.WriteLine("Неверный пароль");
            }

            Console.WriteLine($"Неудачных попыток: {failedAttempts}");
            Console.WriteLine();
        }
    }
}
