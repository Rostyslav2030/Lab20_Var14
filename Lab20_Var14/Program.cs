using System;

namespace Lab20_Var14
{
    // Структура для зберігання дати
    struct DateStruct
    {
        public int Year;
        public int Month;
        public int Day;

        public DateStruct(int year, int month, int day)
        {
            Year = year;
            Month = month;
            Day = day;
        }

        public override string ToString()
        {
            return $"{Day:D2}.{Month:D2}.{Year:D4}";
        }
    }

    class Program
    {
        static readonly string[] DaysUkr = {
            "Понеділок", "Вівторок", "Середа",
            "Четвер", "П’ятниця", "Субота", "Неділя"
        };

        // Функція обчислення дня тижня по даті
        // 1 січня = понеділок (DateTime(1,1,1).DayOfWeek == Monday)
        static string GetDayOfWeek(DateStruct date)
        {
            // Перевірка вхідних даних
            if (date.Year < 1 || date.Year > 9999)
                throw new ArgumentOutOfRangeException("Year", $"Рік повинен бути від 1 до 9999. Введено: {date.Year}");
            if (date.Month < 1 || date.Month > 12)
                throw new ArgumentOutOfRangeException("Month", $"Місяць повинен бути від 1 до 12. Введено: {date.Month}");

            int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
            if (date.Day < 1 || date.Day > daysInMonth)
                throw new ArgumentOutOfRangeException("Day", $"День повинен бути від 1 до {daysInMonth}. Введено: {date.Day}");

            // Обчислення дня тижня
            // DateTime(1,1,1) = Понеділок (згідно з .NET)
            DateTime dt = new DateTime(date.Year, date.Month, date.Day);
            // DayOfWeek: 0=Sunday, 1=Monday, ..., 6=Saturday
            // Перетворюємо на Індекс: 0=Monday, ..., 6=Sunday
            int dow = ((int)dt.DayOfWeek + 6) % 7;
            return DaysUkr[dow];
        }

        static void TestDate(DateStruct date)
        {
            Console.Write($"Дата {date}: ");
            try
            {
                string day = GetDayOfWeek(date);
                Console.WriteLine($"{day}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"[Помилка] {ex.ParamName}: {ex.Message.Split('\n')[0]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Невідома помилка]: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"   → Блок finally: обробку дати {date} завершено.");
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("============================================");
            Console.WriteLine("  Лаб. №20 - Варіант 14 - Нєвєров 203-ТН");
            Console.WriteLine("============================================");
            Console.WriteLine("Обчислення дня тижня по даті (1 січня = Понеділок)");
            Console.WriteLine();

            // Тестові дати (правильні)
            Console.WriteLine("--- Правильні дати ---");
            TestDate(new DateStruct(2025, 1, 1));   // Січень 2025
            TestDate(new DateStruct(2025, 6, 4));   // Сьогодні
            TestDate(new DateStruct(2024, 2, 29));  // Високосний рік
            TestDate(new DateStruct(1, 1, 1));      // Перша дата = Понеділок
            TestDate(new DateStruct(2000, 12, 31));

            // Тестові дати (неправильні) - демонстрація try-catch
            Console.WriteLine();
            Console.WriteLine("--- Неправильні дати (демонстрація обробки виключень) ---");
            TestDate(new DateStruct(2024, 13, 1));  // Неправильний місяць
            TestDate(new DateStruct(2024, 2, 30));  // Такого дня у лютому не існує
            TestDate(new DateStruct(0, 1, 1));      // Рік = 0
            TestDate(new DateStruct(2023, 2, 29));  // 2023 не високосний

            // Інтерактивний режим
            Console.WriteLine();
            Console.WriteLine("--- Введіть свою дату ---");
            try
            {
                Console.Write("Рік:   "); int y = int.Parse(Console.ReadLine());
                Console.Write("Місяць: "); int m = int.Parse(Console.ReadLine());
                Console.Write("День:  "); int d = int.Parse(Console.ReadLine());
                TestDate(new DateStruct(y, m, d));
            }
            catch (FormatException)
            {
                Console.WriteLine("[Помилка] Введіть числові значення!");
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}
