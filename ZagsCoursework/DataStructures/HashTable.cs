using System;
using System.Text;

namespace ZagsCoursework.DataStructures
{
    public enum CellStatus
    {
        Empty = 0,
        Occupied = 1
    }

    public class HashCell<TValue>
    {
        public int Key;
        public TValue? Value;
        public CellStatus Status;

        public HashCell()
        {
            Status = CellStatus.Empty;
            Key = 0;
            Value = default;
        }
    }

    public class HashTable<TValue>
    {
        // ==================== КОНСТАНТЫ УПРАВЛЕНИЯ ТАБЛИЦЕЙ ====================
        private const double A = 0.6180339887;          // Константа Кнута (золотое сечение)
        private const int DefaultCapacity = 17;
        private const int DefaultMinCapacity = 17;
        private const double DefaultUpperLoadFactor = 0.75;
        private const double DefaultLowerLoadFactor = 0.25;
        private const int LinearProbeStep = 1;
        // ========================================================================

        private HashCell<TValue>[] _table;
        private int _capacity;
        private int _minCapacity;
        private double _upperLoadFactor;
        private double _lowerLoadFactor;
        private int _size;
        private bool _isResizing;

        // Конструктор с полными параметрами
        public HashTable(int initialCapacity, int minCapacity, double upperLoadFactor, double lowerLoadFactor)
        {
            _capacity = initialCapacity;
            _minCapacity = minCapacity;
            _upperLoadFactor = upperLoadFactor;
            _lowerLoadFactor = lowerLoadFactor;
            _size = 0;
            _isResizing = false;
            _table = new HashCell<TValue>[_capacity];

            for (int i = 0; i < _capacity; i++)
            {
                _table[i] = new HashCell<TValue>();
            }
        }

        // Конструктор по умолчанию
        public HashTable() : this(DefaultCapacity, DefaultMinCapacity, DefaultUpperLoadFactor, DefaultLowerLoadFactor)
        {
        }

        // Конструктор только с начальным размером (для обратной совместимости)
        public HashTable(int initialCapacity) : this(initialCapacity, DefaultMinCapacity, DefaultUpperLoadFactor, DefaultLowerLoadFactor)
        {
        }
        public int Size => _size;
        public int Capacity => _capacity;

        // Первичная хеш-функция (Мультипликативная, метод Кнута)
        private int HashPrimary(int key)
        {
            double fractional = (key * A) - Math.Floor(key * A);
            return (int)(_capacity * fractional);
        }

        // Разрешение коллизий (Линейное пробирование, k=1)
        private int ResolveCollision(int key, int attempt)
        {
            return (HashPrimary(key) + attempt) % _capacity;
        }

        // Проверка необходимости сдвига при удалении


        // Проверка и изменение размера таблицы
        private void CheckResize()
        {
            if (_isResizing) return;

            double loadFactor = (double)_size / _capacity;

            if (loadFactor >= _upperLoadFactor)
            {
                int newCapacity = _capacity * 2;
                Resize(newCapacity);
            }
            else if (loadFactor < _lowerLoadFactor && _capacity > _minCapacity)
            {
                int newCapacity = Math.Max(_minCapacity, _capacity / 2);
                Resize(newCapacity);
            }
        }

        private void Resize(int newCapacity)
        {
            if (_isResizing) return;
            _isResizing = true;

            HashCell<TValue>[] oldTable = _table;
            int oldCapacity = _capacity;

            _capacity = newCapacity;
            _size = 0;
            _table = new HashCell<TValue>[_capacity];

            for (int i = 0; i < _capacity; i++)
            {
                _table[i] = new HashCell<TValue>();
            }

            for (int i = 0; i < oldCapacity; i++)
            {
                if (oldTable[i].Status == CellStatus.Occupied)
                {
                    for (int attempt = 0; attempt < _capacity; attempt++)
                    {
                        int idx = ResolveCollision(oldTable[i].Key, attempt);

                        if (_table[idx].Status == CellStatus.Empty)
                        {
                            _table[idx].Key = oldTable[i].Key;
                            _table[idx].Value = oldTable[i].Value;
                            _table[idx].Status = CellStatus.Occupied;
                            _size++;
                            break;
                        }
                    }
                }
            }

            _isResizing = false;
        }

        // Добавление элемента
        public bool Add(int key, TValue value, bool checkUniqueness = true)
        {
            for (int attempt = 0; attempt < _capacity; attempt++)
            {
                int idx = ResolveCollision(key, attempt);

                if (_table[idx].Status == CellStatus.Empty)
                {
                    _table[idx].Key = key;
                    _table[idx].Value = value;
                    _table[idx].Status = CellStatus.Occupied;
                    _size++;

                    if (!_isResizing)
                    {
                        CheckResize();
                    }

                    return true;
                }

                if (_table[idx].Status == CellStatus.Occupied && _table[idx].Key == key)
                {
                    if (checkUniqueness)
                    {
                        return false;
                    }
                    else
                    {
                        _table[idx].Value = value;
                        return true;
                    }
                }
            }
            return false;
        }

        // Удаление элемента (с локальным перехешированием)
        // Удаление элемента по ключу методом ПЕРЕВСТАВКИ КЛАСТЕРА
        public bool Remove(int key)
        {
            int idxToDelete = -1;

            // 1. Поиск элемента для удаления
            for (int attempt = 0; attempt < _capacity; attempt++)
            {
                int idx = ResolveCollision(key, attempt);

                if (_table[idx].Status == CellStatus.Empty)
                    break; // Цепочка прервалась, элемента нет

                if (_table[idx].Status == CellStatus.Occupied && _table[idx].Key == key)
                {
                    idxToDelete = idx;
                    break;
                }
            }

            if (idxToDelete == -1) return false; // Элемент не найден

            // 2. Освобождаем целевую ячейку (статус 0 - пусто)
            _table[idxToDelete].Status = CellStatus.Empty;
            _size--;

            // 3. ПЕРЕВСТАВКА КЛАСТЕРА
            // Последовательно извлекаем элементы правее удалённого и повторно вставляем
            int currentIdx = (idxToDelete + 1) % _capacity;

            while (_table[currentIdx].Status == CellStatus.Occupied)
            {
                // Извлекаем элемент
                int keyToReinsert = _table[currentIdx].Key;
                TValue valueToReinsert = _table[currentIdx].Value!;

                // Помечаем текущую ячейку как свободную
                _table[currentIdx].Status = CellStatus.Empty;
                _size--;

                // Повторно вставляем элемент через стандартный метод Add
                Add(keyToReinsert, valueToReinsert, checkUniqueness: false);

                // Переходим к следующей ячейке
                currentIdx = (currentIdx + 1) % _capacity;
            }
            // Цикл прерывается, когда встречаем изначальную пустую ячейку (статус 0)
            // — это означает конец кластера коллизий

            // Проверяем необходимость сужения таблицы
            if (!_isResizing)
            {
                CheckResize();
            }

            return true;
        }

        // Поиск по ключу
        public bool Search(int key, out TValue value, out int steps)
        {
            steps = 0;
            value = default;

            for (int attempt = 0; attempt < _capacity; attempt++)
            {
                int idx = ResolveCollision(key, attempt);
                steps++;

                if (_table[idx].Status == CellStatus.Empty)
                    return false;

                if (_table[idx].Status == CellStatus.Occupied && _table[idx].Key == key)
                {
                    value = _table[idx].Value;
                    return true;
                }
            }
            return false;
        }

        // Метод для отладки
        public string PrintTable()
        {
            string result = $"=== ХЕШ-ТАБЛИЦА ===\n";
            result += $"Размер таблицы: {_capacity}\n";
            result += $"Заполнено ячеек: {_size}\n";
            result += $"Коэффициент загрузки: {(double)_size / _capacity:F2}\n";
            result += $"Мин. размер: {_minCapacity}\n";
            result += $"Верхний коэффициент: {_upperLoadFactor:F2}\n";
            result += $"Нижний коэффициент: {_lowerLoadFactor:F2}\n";
            result += new string('=', 80) + "\n\n";

            for (int i = 0; i < _capacity; i++)
            {
                if (_table[i].Status == CellStatus.Empty)
                {
                    result += $"[{i,3}] | (пусто)\n";
                }
                else
                {
                    int hash = HashPrimary(_table[i].Key);
                    result += $"[{i,3}] | [ЗАНЯТО] Ключ: {_table[i].Key,-10} | Значение(индекс): {_table[i].Value,-5} | Хеш: {hash,-3}\n";
                }
            }
            return result;
        }

        public HashCell<TValue>[] GetCells()
        {
            return _table;
        }

        public int GetCapacity()
        {
            return _capacity;
        }

        public int GetSize()
        {
            return _size;
        }

        public int GetMinCapacity()
        {
            return _minCapacity;
        }


    }
}