using System;
using System.Text;

namespace ZagsCoursework.DataStructures
{
    // Односвязный упорядоченный список (добавление по возрастанию)
    public class SinglyLinkedList<T> where T : IComparable<T>
    {
        private class Node
        {
            public T Data;
            public Node? Next;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node? _head;
        public int Count { get; private set; }

        public SinglyLinkedList()
        {
            _head = null;
            Count = 0;
        }

        // Добавление с сохранением упорядоченности по возрастанию
        public void AddSorted(T item)
        {
            Node newNode = new Node(item);

            // Если список пуст или новый элемент меньше/равен головному
            if (_head == null || item.CompareTo(_head.Data) <= 0)
            {
                newNode.Next = _head;
                _head = newNode;
            }
            else
            {
                Node current = _head;
                // Ищем место для вставки
                while (current.Next != null && current.Next.Data.CompareTo(item) < 0)
                {
                    current = current.Next;
                }
                newNode.Next = current.Next;
                current.Next = newNode;
            }
            Count++;
        }

        // Удаление ВСЕХ вхождений элемента
        public bool RemoveAll(T item)
        {
            bool removed = false;

            // Удаляем из головы
            while (_head != null && _head.Data.CompareTo(item) == 0)
            {
                _head = _head.Next;
                Count--;
                removed = true;
            }

            if (_head == null) return removed;

            // Удаляем из середины и хвоста
            Node current = _head;
            while (current.Next != null)
            {
                if (current.Next.Data.CompareTo(item) == 0)
                {
                    current.Next = current.Next.Next;
                    Count--;
                    removed = true;
                }
                else
                {
                    current = current.Next;
                }
            }
            return removed;
        }

        // Обновление старого значения на новое (нужно при перемещении элементов в массиве)
        public bool Update(T oldValue, T newValue)
        {
            Node current = _head;
            while (current != null)
            {
                if (current.Data.CompareTo(oldValue) == 0)
                {
                    current.Data = newValue;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public bool Contains(T item)
        {
            Node current = _head;
            while (current != null)
            {
                if (current.Data.CompareTo(item) == 0) return true;
                current = current.Next;
            }
            return false;
        }

        // Строковое представление списка
        public override string ToString()
        {
            if (_head == null) return "(пусто)";

            var sb = new StringBuilder();
            var current = _head;
            bool first = true;

            while (current != null)
            {
                if (!first) sb.Append(", ");
                sb.Append(current.Data);
                current = current.Next;
                first = false;
            }
            return sb.ToString();
        }

        public bool IsEmpty() => _head == null;

        // Метод для получения всех элементов (для отладки и сохранения)
        public T[] ToArray()
        {
            T[] result = new T[Count];
            Node current = _head;
            int i = 0;
            while (current != null)
            {
                result[i++] = current.Data;
                current = current.Next;
            }
            return result;
        }
    }
}