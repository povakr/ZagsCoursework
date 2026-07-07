using System;
using System.IO;
using ZagsCoursework.Models;
using ZagsCoursework.DataStructures;

namespace ZagsCoursework.Services
{
    public class StatementManager
    {
        private StaticArray<Statement> _statements;
        private HashTable<int> _hashTable;

        private int _initialCapacity;
        private int _minCapacity;
        private double _upperLoadFactor;
        private double _lowerLoadFactor;

        public StatementManager(int initialCapacity, int minCapacity, double upperLoadFactor, double lowerLoadFactor)
        {
            _initialCapacity = initialCapacity;
            _minCapacity = minCapacity;
            _upperLoadFactor = upperLoadFactor;
            _lowerLoadFactor = lowerLoadFactor;

            _statements = new StaticArray<Statement>();
            _hashTable = new HashTable<int>(initialCapacity, minCapacity, upperLoadFactor, lowerLoadFactor);
        }

        public StatementManager() : this(17, 17, 0.75, 0.25)
        {
        }

        public bool AddStatement(int actNumber, FIO groom, FIO bride, out string errorMessage)
        {
            errorMessage = "";

            if (!DataValidator.IsValidNumber(actNumber))
            {
                errorMessage = "Некорректный номер акта (1-999999)";
                return false;
            }

            if (!DataValidator.IsValidFIO(groom))
            {
                errorMessage = "Некорректное ФИО жениха";
                return false;
            }

            if (!DataValidator.IsValidFIO(bride))
            {
                errorMessage = "Некорректное ФИО невесты";
                return false;
            }

            if (_hashTable.Search(actNumber, out _, out _))
            {
                errorMessage = "Заявление с таким номером акта уже существует";
                return false;
            }

            int index = _statements.Add(new Statement(actNumber, groom, bride));
            if (index == -1)
            {
                errorMessage = "Массив заявлений переполнен (максимум 1000 записей)";
                return false;
            }

            _hashTable.Add(actNumber, index);
            return true;
        }

        public bool RemoveStatement(int index, out string errorMessage)
        {
            errorMessage = "";

            if (index < 0 || index >= _statements.Count)
            {
                errorMessage = "Некорректный индекс";
                return false;
            }

            Statement statement = _statements[index];
            _hashTable.Remove(statement.ActNumber);

            int movedIndex = _statements.RemoveAtSwapWithLast(index);

            if (movedIndex != -1)
            {
                Statement movedStatement = _statements[index];
                _hashTable.Remove(movedStatement.ActNumber);
                _hashTable.Add(movedStatement.ActNumber, index, checkUniqueness: false);
            }

            return true;
        }

        public bool SearchByNumber(int actNumber, out Statement result, out int steps)
        {
            steps = 0;
            result = null;

            if (_hashTable.Search(actNumber, out int index, out steps))
            {
                result = _statements[index];
                return true;
            }

            return false;
        }

        public bool LoadFromFile(string filename, out string errorMessage)
        {
            errorMessage = "";

            if (!File.Exists(filename))
            {
                errorMessage = $"Файл {filename} не найден";
                return false;
            }

            _statements = new StaticArray<Statement>();
            _hashTable = new HashTable<int>(_initialCapacity, _minCapacity, _upperLoadFactor, _lowerLoadFactor);

            try
            {
                string[] lines = File.ReadAllLines(filename);

                for (int lineNum = 0; lineNum < lines.Length; lineNum++)
                {
                    string line = lines[lineNum];
                    int displayLine = lineNum + 1;

                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length != 3)
                    {
                        errorMessage = $"Строка {displayLine}: Некорректный формат (ожидается 3 поля, получено {parts.Length})";
                        return false;
                    }

                    parts[0] = parts[0].Trim('"');
                    parts[1] = parts[1].Trim('"');
                    parts[2] = parts[2].Trim('"');

                    if (!int.TryParse(parts[0], out int actNumber))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректный номер акта '{parts[0]}'";
                        return false;
                    }

                    if (!FIO.TryParse(parts[1], out FIO groom))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректное ФИО жениха '{parts[1]}'";
                        return false;
                    }

                    if (!FIO.TryParse(parts[2], out FIO bride))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректное ФИО невесты '{parts[2]}'";
                        return false;
                    }

                    if (!AddStatement(actNumber, groom, bride, out string addError))
                    {
                        errorMessage = $"Строка {displayLine}: {addError}";
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Ошибка чтения файла: {ex.Message}";
                return false;
            }
        }

        public bool SaveToFile(string filename, out string errorMessage)
        {
            errorMessage = "";

            try
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    for (int i = 0; i < _statements.Count; i++)
                    {
                        Statement s = _statements[i];
                        writer.WriteLine($"\"{s.ActNumber}\";\"{s.Groom}\";\"{s.Bride}\"");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Ошибка записи файла: {ex.Message}";
                return false;
            }
        }

        public StaticArray<Statement> GetAllStatements()
        {
            return _statements;
        }

        public HashTable<int> GetHashTable()
        {
            return _hashTable;
        }

        public string PrintHashTable()
        {
            return _hashTable.PrintTable();
        }
    }
}