using System;
using ZagsCoursework.Models;

namespace ZagsCoursework.Services
{
    public static class DataValidator
    {
        public static bool IsValidFIO(FIO fio, bool isEmployee = false)
        {
            if (fio == null) return false;
            int maxLen = isEmployee ? 50 : 20;
            return IsValidWord(fio.Surname, 2, maxLen) &&
                   IsValidWord(fio.Name, 2, maxLen) &&
                   IsValidWord(fio.Patronymic, 2, maxLen);
        }

        private static bool IsValidWord(string word, int minLen, int maxLen)
        {
            if (string.IsNullOrEmpty(word) || word.Length < minLen || word.Length > maxLen)
                return false;
            if (!char.IsUpper(word[0])) return false;
            for (int i = 1; i < word.Length; i++)
            {
                if (!char.IsLower(word[i])) return false;
                if (!IsRussianLetter(word[i])) return false;
            }
            return IsRussianLetter(word[0]);
        }

        private static bool IsRussianLetter(char c)
        {
            return (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') || c == 'Ё' || c == 'ё';
        }

        // Проверка "Вид услуг"
        public static bool IsValidServiceType(string serviceType)
        {
            if (string.IsNullOrEmpty(serviceType)) return false;
            if (serviceType.Length < 2 || serviceType.Length > 50) return false;

            string[] words = serviceType.Split(' ');
            if (words.Length == 0) return false;

            for (int w = 0; w < words.Length; w++)
            {
                string word = words[w];
                if (string.IsNullOrEmpty(word)) return false;

                for (int i = 0; i < word.Length; i++)
                {
                    if (!IsRussianLetter(word[i])) return false;

                    if (w == 0)
                    {
                        if (i == 0 && !char.IsUpper(word[i])) return false;
                        if (i > 0 && !char.IsLower(word[i])) return false;
                    }
                    else
                    {
                        if (!char.IsLower(word[i])) return false;
                    }
                }
            }

            return true;
        }

        public static bool IsValidDate(Date date)
        {
            if (date.Year < 1970 || date.Year > 2999) return false;
            if (date.Month < 1 || date.Month > 12) return false;
            int maxDay = 31;
            if (date.Month == 4 || date.Month == 6 || date.Month == 9 || date.Month == 11)
            {
                maxDay = 30;
            }
            else if (date.Month == 2)
            {
                bool isLeap = false;
                if (date.Year % 400 == 0) isLeap = true;
                else if (date.Year % 100 == 0) isLeap = false;
                else if (date.Year % 4 == 0) isLeap = true;
                maxDay = isLeap ? 29 : 28;
            }
            return date.Day >= 1 && date.Day <= maxDay;
        }

        public static bool IsValidNumber(int number)
        {
            return number >= 1 && number <= 999999;
        }
    }
}