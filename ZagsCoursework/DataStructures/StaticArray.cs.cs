using System;

namespace ZagsCoursework.DataStructures
{
    // Статический массив записей фиксированной размерности 1000
    public class StaticArray<T>
    {
        private T[] _array;
        private int _size;
        private const int MaxCapacity = 1000;

        public StaticArray()
        {
            _array = new T[MaxCapacity];
            _size = 0;
        }

        // Свойство для получения текущего количества элементов
        public int Count => _size;

        // Максимальная ёмкость массива
        public int Capacity => MaxCapacity;

        // Индексатор для доступа по индексу
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _size)
                    throw new IndexOutOfRangeException();
                return _array[index];
            }
            set
            {
                if (index < 0 || index >= _size)
                    throw new IndexOutOfRangeException();
                _array[index] = value;
            }
        }

        // Добавление элемента в конец (возвращает индекс добавленного элемента)
        // Возвращает -1 если массив переполнен
        public int Add(T item)
        {
            if (_size >= MaxCapacity)
            {
                return -1; // Массив переполнен
            }
            _array[_size] = item;
            int index = _size;
            _size++;
            return index;
        }

        // Удаление по индексу (O(1) - меняем местами с последним элементом)
        // Возвращает старый индекс последнего элемента, который был перемещён
        public int RemoveAtSwapWithLast(int index)
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException();

            int movedIndex = -1;

            if (index != _size - 1)
            {
                int lastIndex = _size - 1;
                _array[index] = _array[lastIndex]; // Перемещаем последний на место удалённого
                _array[lastIndex] = default;       // Очищаем ссылку
                movedIndex = lastIndex;            // Запоминаем, кто переехал
            }
            else
            {
                _array[index] = default;
            }

            _size--;
            return movedIndex;
        }

        // Очистка массива
        public void Clear()
        {
            for (int i = 0; i < _size; i++)
            {
                _array[i] = default;
            }
            _size = 0;
        }
    }
}