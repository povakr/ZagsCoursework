using System;
using ZagsCoursework.Services;

namespace ZagsCoursework.Models
{
    public class FIO : IComparable<FIO>
    {
        public string Surname;
        public string Name;
        public string Patronymic;

        public FIO(string surname, string name, string patronymic)
        {
            Surname = surname;
            Name = name;
            Patronymic = patronymic;
        }

        // Сравнение для дерева (по фамилии, потом по имени, потом по отчеству)
        public int CompareTo(FIO? other)
        {
            if (other == null) return 1;

            int cmp = string.Compare(Surname, other.Surname, StringComparison.Ordinal);
            if (cmp != 0) return cmp;

            cmp = string.Compare(Name, other.Name, StringComparison.Ordinal);
            if (cmp != 0) return cmp;

            return string.Compare(Patronymic, other.Patronymic, StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return $"{Surname} {Name} {Patronymic}";
        }

        public static bool TryParse(string input, out FIO? fio)
        {
            fio = null;
            string[] parts = input.Split(' ');
            if (parts.Length != 3) return false;

            fio = new FIO(parts[0], parts[1], parts[2]);
            return DataValidator.IsValidFIO(fio);
        }

        public static bool TryParseEmployee(string input, out FIO? fio)
        {
            fio = null;
            string[] parts = input.Split(' ');
            if (parts.Length != 3) return false;

            fio = new FIO(parts[0], parts[1], parts[2]);
            return DataValidator.IsValidFIO(fio, isEmployee: true);
        }
    }
}