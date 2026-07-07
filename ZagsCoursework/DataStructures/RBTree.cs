using System;
using System.Text;
using ZagsCoursework.DataStructures;

namespace ZagsCoursework.DataStructures
{
    public enum Color { RED, BLACK }

    public class RBTreeNode<TKey, TValue> where TKey : IComparable<TKey>
    {
        public TKey Key;
        public TValue Value;
        public RBTreeNode<TKey, TValue>? Left;
        public RBTreeNode<TKey, TValue>? Right;
        public RBTreeNode<TKey, TValue>? Parent;
        public Color Color;

        public RBTreeNode(TKey key, TValue value, RBTreeNode<TKey, TValue>? nil, Color color = Color.RED)
        {
            Key = key;
            Value = value;
            Left = nil;
            Right = nil;
            Parent = nil;
            Color = color;
        }
    }

    public class RBTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        private RBTreeNode<TKey, TValue> _root;
        private RBTreeNode<TKey, TValue> _nil; // sentinel

        public RBTree()
        {
            _nil = new RBTreeNode<TKey, TValue>(default!, default!, null!, Color.BLACK);
            _nil.Left = _nil.Right = _nil.Parent = _nil;
            _root = _nil;
        }

        public RBTreeNode<TKey, TValue> Root => _root;
        public RBTreeNode<TKey, TValue> Nil => _nil;

        // ==================== ПОВОРОТЫ ====================

        private void LeftRotate(RBTreeNode<TKey, TValue> x)
        {
            RBTreeNode<TKey, TValue> y = x.Right!;
            x.Right = y.Left;
            if (y.Left != _nil)
                y.Left!.Parent = x;
            y.Parent = x.Parent;
            if (x.Parent == _nil)
                _root = y;
            else if (x == x.Parent!.Left)
                x.Parent.Left = y;
            else
                x.Parent.Right = y;
            y.Left = x;
            x.Parent = y;
        }

        private void RightRotate(RBTreeNode<TKey, TValue> x)
        {
            RBTreeNode<TKey, TValue> y = x.Left!;
            x.Left = y.Right;
            if (y.Right != _nil)
                y.Right!.Parent = x;
            y.Parent = x.Parent;
            if (x.Parent == _nil)
                _root = y;
            else if (x == x.Parent!.Right)
                x.Parent.Right = y;
            else
                x.Parent.Left = y;
            y.Right = x;
            x.Parent = y;
        }

        // ==================== INSERT FIXUP ====================

        private void InsertFixup(RBTreeNode<TKey, TValue> z)
        {
            while (z.Parent!.Color == Color.RED)
            {
                if (z.Parent == z.Parent.Parent!.Left)
                {
                    RBTreeNode<TKey, TValue> y = z.Parent.Parent.Right!; // дядя
                    if (y.Color == Color.RED) // Случай 1
                    {
                        z.Parent.Color = Color.BLACK;
                        y.Color = Color.BLACK;
                        z.Parent.Parent.Color = Color.RED;
                        z = z.Parent.Parent;
                    }
                    else
                    {
                        if (z == z.Parent.Right) // Случай 2
                        {
                            z = z.Parent;
                            LeftRotate(z);
                        }
                        // Случай 3
                        z.Parent.Color = Color.BLACK;
                        z.Parent.Parent.Color = Color.RED;
                        RightRotate(z.Parent.Parent);
                    }
                }
                else
                {
                    // Симметрично
                    RBTreeNode<TKey, TValue> y = z.Parent.Parent.Left!;
                    if (y.Color == Color.RED)
                    {
                        z.Parent.Color = Color.BLACK;
                        y.Color = Color.BLACK;
                        z.Parent.Parent.Color = Color.RED;
                        z = z.Parent.Parent;
                    }
                    else
                    {
                        if (z == z.Parent.Left)
                        {
                            z = z.Parent;
                            RightRotate(z);
                        }
                        z.Parent.Color = Color.BLACK;
                        z.Parent.Parent.Color = Color.RED;
                        LeftRotate(z.Parent.Parent);
                    }
                }
            }
            _root.Color = Color.BLACK;
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ УДАЛЕНИЯ ====================

        private void Transplant(RBTreeNode<TKey, TValue> u, RBTreeNode<TKey, TValue> v)
        {
            if (u.Parent == _nil)
                _root = v;
            else if (u == u.Parent!.Left)
                u.Parent.Left = v;
            else
                u.Parent.Right = v;
            v.Parent = u.Parent;
        }

        private RBTreeNode<TKey, TValue> Minimum(RBTreeNode<TKey, TValue> x)
        {
            while (x.Left != _nil)
                x = x.Left;
            return x;
        }

        private void DeleteFixup(RBTreeNode<TKey, TValue> x)
        {
            while (x != _root && x.Color == Color.BLACK)
            {
                if (x == x.Parent!.Left)
                {
                    RBTreeNode<TKey, TValue> w = x.Parent.Right!; // брат
                    if (w.Color == Color.RED) // Случай 1
                    {
                        w.Color = Color.BLACK;
                        x.Parent.Color = Color.RED;
                        LeftRotate(x.Parent);
                        w = x.Parent.Right!;
                    }
                    if (w.Left!.Color == Color.BLACK && w.Right!.Color == Color.BLACK) // Случай 2
                    {
                        w.Color = Color.RED;
                        x = x.Parent;
                    }
                    else
                    {
                        if (w.Right.Color == Color.BLACK) // Случай 3
                        {
                            w.Left.Color = Color.BLACK;
                            w.Color = Color.RED;
                            RightRotate(w);
                            w = x.Parent.Right!;
                        }
                        // Случай 4
                        w.Color = x.Parent.Color;
                        x.Parent.Color = Color.BLACK;
                        w.Right.Color = Color.BLACK;
                        LeftRotate(x.Parent);
                        x = _root;
                    }
                }
                else
                {
                    // Симметрично
                    RBTreeNode<TKey, TValue> w = x.Parent.Left!;
                    if (w.Color == Color.RED)
                    {
                        w.Color = Color.BLACK;
                        x.Parent.Color = Color.RED;
                        RightRotate(x.Parent);
                        w = x.Parent.Left!;
                    }
                    if (w.Right!.Color == Color.BLACK && w.Left!.Color == Color.BLACK)
                    {
                        w.Color = Color.RED;
                        x = x.Parent;
                    }
                    else
                    {
                        if (w.Left.Color == Color.BLACK)
                        {
                            w.Right.Color = Color.BLACK;
                            w.Color = Color.RED;
                            LeftRotate(w);
                            w = x.Parent.Left!;
                        }
                        w.Color = x.Parent.Color;
                        x.Parent.Color = Color.BLACK;
                        w.Left.Color = Color.BLACK;
                        RightRotate(x.Parent);
                        x = _root;
                    }
                }
            }
            x.Color = Color.BLACK;
        }

        private void DeleteNode(RBTreeNode<TKey, TValue> z)
        {
            RBTreeNode<TKey, TValue> y = z;
            RBTreeNode<TKey, TValue> x;
            Color yOrigColor = y.Color;

            if (z.Left == _nil)
            {
                x = z.Right!;
                Transplant(z, z.Right!);
            }
            else if (z.Right == _nil)
            {
                x = z.Left!;
                Transplant(z, z.Left!);
            }
            else
            {
                y = Minimum(z.Right!);
                yOrigColor = y.Color;
                x = y.Right!;
                if (y.Parent == z)
                {
                    x.Parent = y;
                }
                else
                {
                    Transplant(y, y.Right!);
                    y.Right = z.Right;
                    y.Right!.Parent = y;
                }
                Transplant(z, y);
                y.Left = z.Left;
                y.Left!.Parent = y;
                y.Color = z.Color;
            }

            if (yOrigColor == Color.BLACK)
                DeleteFixup(x);
        }

        // ==================== ПУБЛИЧНЫЕ МЕТОДЫ ====================

        // Поиск узла по ключу
        public RBTreeNode<TKey, TValue>? Search(TKey key)
        {
            RBTreeNode<TKey, TValue> cur = _root;
            while (cur != _nil)
            {
                int cmp = key.CompareTo(cur.Key);
                if (cmp == 0) return cur;
                cur = cmp < 0 ? cur.Left! : cur.Right!;
            }
            return null;
        }

        // Поиск по ключу с подсчётом шагов
        public RBTreeNode<TKey, TValue>? SearchWithSteps(TKey key, out int steps)
        {
            steps = 0;
            RBTreeNode<TKey, TValue> cur = _root;
            while (cur != _nil)
            {
                steps++;
                int cmp = key.CompareTo(cur.Key);
                if (cmp == 0) return cur;
                cur = cmp < 0 ? cur.Left! : cur.Right!;
            }
            return null;
        }

        // Добавление: если ключ уже есть, возвращает существующий узел (не дублирует)
        public RBTreeNode<TKey, TValue> Insert(TKey key, TValue value)
        {
            RBTreeNode<TKey, TValue>? existing = Search(key);
            if (existing != null) return existing;

            RBTreeNode<TKey, TValue> z = new RBTreeNode<TKey, TValue>(key, value, _nil);
            RBTreeNode<TKey, TValue> y = _nil;
            RBTreeNode<TKey, TValue> x = _root;

            while (x != _nil)
            {
                y = x;
                if (z.Key.CompareTo(x.Key) < 0) x = x.Left!;
                else x = x.Right!;
            }
            z.Parent = y;
            if (y == _nil) _root = z;
            else if (z.Key.CompareTo(y.Key) < 0) y.Left = z;
            else y.Right = z;

            z.Left = _nil;
            z.Right = _nil;
            z.Color = Color.RED;

            InsertFixup(z);
            return z;
        }

        // Удаление по ключу
        public bool Remove(TKey key)
        {
            RBTreeNode<TKey, TValue>? z = Search(key);
            if (z == null) return false;
            DeleteNode(z);
            return true;
        }

        // ==================== ОБХОДЫ ====================

        // Прямой обход (pre-order): корень → лево → право
        public void Preorder(Action<TKey, TValue> visit)
        {
            PreorderRecursive(_root, visit);
        }

        private void PreorderRecursive(RBTreeNode<TKey, TValue> x, Action<TKey, TValue> visit)
        {
            if (x != _nil)
            {
                visit(x.Key, x.Value);
                PreorderRecursive(x.Left!, visit);
                PreorderRecursive(x.Right!, visit);
            }
        }

        // Симметричный обход (in-order)
        public void Inorder(Action<TKey, TValue> visit)
        {
            InorderRecursive(_root, visit);
        }

        private void InorderRecursive(RBTreeNode<TKey, TValue> x, Action<TKey, TValue> visit)
        {
            if (x != _nil)
            {
                InorderRecursive(x.Left!, visit);
                visit(x.Key, x.Value);
                InorderRecursive(x.Right!, visit);
            }
        }

        // ==================== ПЕЧАТЬ ДЕРЕВА ====================

        // Печать структуры дерева (повёрнутое на 90 градусов: правое сверху)
        public string PrintTree()
        {
            if (_root == _nil)
            {
                return "(дерево пусто)\n";
            }
            var sb = new StringBuilder();
            PrintTreeRecursive(_root, sb, 0);
            return sb.ToString();
        }

        private void PrintTreeRecursive(RBTreeNode<TKey, TValue> x, StringBuilder sb, int indent)
        {
            if (x != _nil)
            {
                // Сначала правое поддерево (будет сверху)
                PrintTreeRecursive(x.Right!, sb, indent + 4);

                // Отступы
                for (int i = 0; i < indent; i++)
                {
                    sb.Append("\t");
                }

                // Цвет узла
                string color = x.Color == Color.RED ? "К" : "Ч";

                // Ключ
                sb.Append($"[{color}] {x.Key}");

                // Если значение - список индексов, выводим его
                if (x.Value is SinglyLinkedList<int> list)
                {
                    sb.Append($" → индексы: {list}");
                }
                else if (x.Value is int intVal)
                {
                    sb.Append($" → {intVal}");
                }
                else if (x.Value != null)
                {
                    sb.Append($" → {x.Value}");
                }

                sb.AppendLine();

                // Левое поддерево (будет снизу)
                PrintTreeRecursive(x.Left!, sb, indent + 4);
            }
        }

        public bool Empty() => _root == _nil;
    }
}