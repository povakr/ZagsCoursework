using System;
using ZagsCoursework.Services;

namespace ZagsCoursework.Models
{
    public struct Date : IComparable<Date>
    {
        public int Day;
        public int Month; // 1-12
        public int Year;

        // Конструктор
        public Date(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        // Метод для сравнения дат (нужен для дерева)
        public int CompareTo(Date other)
        {
            if (Year != other.Year) return Year.CompareTo(other.Year);
            if (Month != other.Month) return Month.CompareTo(other.Month);
            return Day.CompareTo(other.Day);
        }

        // Переопределяем ToString, чтобы красиво печатать "14 январь 2024"
        public override string ToString()
        {
            string[] months = { "", "январь", "февраль", "март", "апрель", "май", "июнь",
                                "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь" };
            return $"{Day:D2} {months[Month]} {Year}";
        }

        // Метод для парсинга из строки "14 январь 2024"
        public static bool TryParse(string input, out Date date)
        {
            date = new Date();
            string[] parts = input.Split(' ');
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out int day)) return false;
            if (!int.TryParse(parts[2], out int year)) return false;

            int month = GetMonthNumber(parts[1]);
            if (month == 0) return false;

            date = new Date(day, month, year);
            return DataValidator.IsValidDate(date); // ИСПРАВЛЕНО: DataValidator вместо Validator
        }

        private static int GetMonthNumber(string monthName)
        {
            string[] months = { "", "январь", "февраль", "март", "апрель", "май", "июнь",
                                "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь" };
            for (int i = 1; i < months.Length; i++)
            {
                if (months[i] == monthName.ToLower()) return i;
            }
            return 0;
        }
    }
}