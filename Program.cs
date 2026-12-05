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

            Console.WriteLine("Шаг 5. Знакомство с do-while:");

            int entries = 0;
            string answer;

            do
            {
                entries++;
                Console.Write("Добавить запись? (да/нет): ");
                answer = (Console.ReadLine() ?? "").Trim().ToLower();
            }
            while (answer == "да" || answer == "д" || answer == "yes" || answer == "y");

            Console.WriteLine($"Записей добавлено: {entries}");
            Console.WriteLine();

            Console.WriteLine("Задача А. Таблица умножения:");

            int tableNumber = 7;
            int multiplier = 1;

            while (multiplier <= 10)
            {
                Console.WriteLine($"{tableNumber} x {multiplier} = {tableNumber * multiplier}");
                multiplier++;
            }
            Console.WriteLine();

            Console.WriteLine("Задача В. Прочитанные страницы:");

            int pagesTotal = 0;
            int days = 0;

            Console.Write("Сколько страниц за день (-1 — завершить): ");
            int pages = int.Parse(Console.ReadLine() ?? "");

            while (pages != -1)
            {
                pagesTotal += pages;
                days++;

                Console.Write("Сколько страниц за день (-1 — завершить): ");
                pages = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Всего страниц: {pagesTotal}, дней: {days}");
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);

            Console.WriteLine("Дополнительное задание. Банкомат:");
            Atm();
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Обратный отсчёт:");

            int number = 5;

            while (number >= 1)
            {
                Console.WriteLine(number);
                number--;
            }

            Console.WriteLine("Старт!");
            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Сумма положительных чисел:");

            int positiveSum = 0;

            Console.Write("Введите число (0 — завершить): ");
            int number = int.Parse(Console.ReadLine() ?? "");

            while (number != 0)
            {
                if (number > 0)
                {
                    positiveSum += number;
                }

                Console.Write("Введите число (0 — завершить): ");
                number = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Сумма положительных чисел: {positiveSum}");
            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Таблица квадратов:");

            int limit = 6;
            int number = 1;

            while (number <= limit)
            {
                Console.WriteLine($"{number} -> {number * number}");
                number++;
            }

            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Подсчёт символов:");

            int symbols = 0;

            Console.Write("Введите символ (q — завершить): ");
            string symbol = (Console.ReadLine() ?? "").Trim().ToLower();

            while (symbol != "q")
            {
                symbols++;

                Console.Write("Введите символ (q — завершить): ");
                symbol = (Console.ReadLine() ?? "").Trim().ToLower();
            }

            Console.WriteLine($"Символов введено: {symbols}");
            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Подбор кода домофона:");

            string correctCode = "1234";

            while (true)
            {
                Console.Write("Введите код: ");
                string code = (Console.ReadLine() ?? "").Trim();

                if (code == correctCode)
                {
                    Console.WriteLine("Дверь открыта");
                    break;
                }

                Console.WriteLine("Неверный код");
            }

            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Количество цифр в числе:");

            Console.Write("Введите положительное число: ");
            int number = int.Parse(Console.ReadLine() ?? "");

            int digits = 0;

            while (number != 0)
            {
                number = number / 10;
                digits++;
            }

            Console.WriteLine($"Цифр в числе: {digits}");
            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Средняя температура за неделю:");

            double temperatureSum = 0;
            int day = 1;

            while (day <= 7)
            {
                Console.Write($"Температура за день {day}: ");
                double temperature = ReadDouble();
                temperatureSum += temperature;
                day++;
            }

            Console.WriteLine($"Средняя температура: {temperatureSum / 7:F1}");
            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Три попытки входа:");

            string password = "1234";
            int attempts = 0;
            bool entered = false;

            while (attempts < 3 && !entered)
            {
                Console.Write("Введите пароль: ");
                string input = (Console.ReadLine() ?? "").Trim();
                attempts++;

                if (input == password)
                {
                    entered = true;
                }
            }

            if (entered)
            {
                Console.WriteLine("Доступ разрешён");
            }
            else
            {
                Console.WriteLine("Доступ заблокирован");
            }

            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Сумма чётных чисел:");

            int limit = 10;
            int number = 1;
            int evenSum = 0;

            while (number <= limit)
            {
                if (number % 2 == 0)
                {
                    evenSum += number;
                }

                number++;
            }

            Console.WriteLine($"Сумма чётных чисел от 1 до {limit}: {evenSum}");
            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Подсчёт отличных оценок:");

            int excellent = 0;

            Console.Write("Введите оценку (-1 — завершить): ");
            int mark = int.Parse(Console.ReadLine() ?? "");

            while (mark != -1)
            {
                if (mark == 5)
                {
                    excellent++;
                }

                Console.Write("Введите оценку (-1 — завершить): ");
                mark = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Отличных оценок: {excellent}");
            Console.WriteLine();
        }

        static void Atm()
        {
            string pin = "0000";
            int attempts = 0;
            bool unlocked = false;

            while (attempts < 3 && !unlocked)
            {
                Console.Write("Введите PIN: ");
                string input = (Console.ReadLine() ?? "").Trim();
                attempts++;

                if (input == pin)
                {
                    unlocked = true;
                }
            }

            if (!unlocked)
            {
                Console.WriteLine("Карта заблокирована");
                return;
            }

            int withdrawn = 0;

            Console.Write("Сумма снятия (0 — завершить): ");
            int amount = int.Parse(Console.ReadLine() ?? "");

            while (amount != 0)
            {
                withdrawn += amount;

                Console.Write("Сумма снятия (0 — завершить): ");
                amount = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine($"Снято: {withdrawn} руб.");
        }

        static double ReadDouble()
        {
            string text = Console.ReadLine() ?? "";
            return double.Parse(text.Replace('.', ','));
        }
    }
}
