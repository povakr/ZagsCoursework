using System;
using System.IO;
using ZagsCoursework.Models;
using ZagsCoursework.DataStructures;

namespace ZagsCoursework.Services
{
    public class RegistrationManager
    {
        private StaticArray<Registration> _registrations;
        private RBTree<int, SinglyLinkedList<int>> _actNumberTree; // КЧ №1: ключ = Номер акта (не уникальное)
        private RBTree<FIO, SinglyLinkedList<int>> _employeeTree; // КЧ №2: ключ = Сотрудник
        private StatementManager _statementManager;

        public RegistrationManager()
        {
            _registrations = new StaticArray<Registration>();
            _actNumberTree = new RBTree<int, SinglyLinkedList<int>>();
            _employeeTree = new RBTree<FIO, SinglyLinkedList<int>>();
        }

        public void SetStatementManager(StatementManager manager)
        {
            _statementManager = manager;
        }

        public bool AddRegistration(int actNumber, Date regDate, string serviceType, FIO employee, out string errorMessage)
        {
            errorMessage = "";

            if (!DataValidator.IsValidNumber(actNumber))
            {
                errorMessage = "Некорректный номер акта (1-999999)";
                return false;
            }

            if (!DataValidator.IsValidDate(regDate))
            {
                errorMessage = "Некорректная дата регистрации";
                return false;
            }

            if (!DataValidator.IsValidServiceType(serviceType))
            {
                errorMessage = "Некорректный вид услуг";
                return false;
            }

            if (!DataValidator.IsValidFIO(employee, isEmployee: true))
            {
                errorMessage = "Некорректное ФИО сотрудника";
                return false;
            }

            if (_statementManager == null)
            {
                errorMessage = "Менеджер заявлений не инициализирован";
                return false;
            }

            if (!_statementManager.SearchByNumber(actNumber, out Statement statement, out _))
            {
                errorMessage = $"Нарушение целостности: Заявление с номером акта {actNumber} не найдено.";
                return false;
            }

            // Проверка на полный дубликат
            for (int i = 0; i < _registrations.Count; i++)
            {
                Registration r = _registrations[i];
                if (r.ActNumber == actNumber && r.RegDate.CompareTo(regDate) == 0 &&
                    r.ServiceType == serviceType && r.Employee.ToString() == employee.ToString())
                {
                    errorMessage = "Такая регистрация уже существует (полный дубликат)";
                    return false;
                }
            }

            int index = _registrations.Add(new Registration(actNumber, regDate, serviceType, employee));
            if (index == -1)
            {
                errorMessage = "Массив регистраций переполнен (максимум 1000 записей)";
                return false;
            }

            // КЧ №1 (по номеру акта) — упорядоченная вставка
            var actNode = _actNumberTree.Search(actNumber);
            if (actNode == null)
            {
                var newList = new SinglyLinkedList<int>();
                newList.AddSorted(index);
                _actNumberTree.Insert(actNumber, newList);
            }
            else
            {
                actNode.Value.AddSorted(index);
            }

            // КЧ №2 (по сотруднику) — упорядоченная вставка
            var empNode = _employeeTree.Search(employee);
            if (empNode == null)
            {
                var newList = new SinglyLinkedList<int>();
                newList.AddSorted(index);
                _employeeTree.Insert(employee, newList);
            }
            else
            {
                empNode.Value.AddSorted(index);
            }

            return true;
        }

        public bool RemoveRegistration(int index, out string errorMessage)
        {
            errorMessage = "";

            if (index < 0 || index >= _registrations.Count)
            {
                errorMessage = "Некорректный индекс";
                return false;
            }

            Registration reg = _registrations[index];

            // Удаление из КЧ №1
            var actNode = _actNumberTree.Search(reg.ActNumber);
            if (actNode != null)
            {
                actNode.Value.RemoveAll(index);
                if (actNode.Value.IsEmpty())
                {
                    _actNumberTree.Remove(reg.ActNumber);
                }
            }

            // Удаление из КЧ №2
            var empNode = _employeeTree.Search(reg.Employee);
            if (empNode != null)
            {
                empNode.Value.RemoveAll(index);
                if (empNode.Value.IsEmpty())
                {
                    _employeeTree.Remove(reg.Employee);
                }
            }

            int movedIndex = _registrations.RemoveAtSwapWithLast(index);

            if (movedIndex != -1)
            {
                Registration movedReg = _registrations[index];

                var movedActNode = _actNumberTree.Search(movedReg.ActNumber);
                if (movedActNode != null)
                {
                    movedActNode.Value.Update(movedIndex, index);
                }

                var movedEmpNode = _employeeTree.Search(movedReg.Employee);
                if (movedEmpNode != null)
                {
                    movedEmpNode.Value.Update(movedIndex, index);
                }
            }

            return true;
        }

        public bool SearchByActNumber(int actNumber, out Registration result)
        {
            result = null;

            var node = _actNumberTree.Search(actNumber);
            if (node != null && !node.Value.IsEmpty())
            {
                int[] indices = node.Value.ToArray();
                result = _registrations[indices[0]];
                return true;
            }

            return false;
        }

        public bool SearchByActNumberWithSteps(int actNumber, out Registration result, out int steps)
        {
            result = null;
            steps = 0;

            var node = _actNumberTree.SearchWithSteps(actNumber, out steps);
            if (node != null && !node.Value.IsEmpty())
            {
                int[] indices = node.Value.ToArray();
                result = _registrations[indices[0]];
                return true;
            }

            return false;
        }

        public StaticArray<Registration> GetRegistrationsByEmployeeAndPeriod(FIO employee, Date startDate, Date endDate)
        {
            var result = new StaticArray<Registration>();

            var empNode = _employeeTree.Search(employee);
            if (empNode == null)
                return result;

            int[] indices = empNode.Value.ToArray();
            foreach (int idx in indices)
            {
                Registration reg = _registrations[idx];
                if (reg.RegDate.CompareTo(startDate) >= 0 && reg.RegDate.CompareTo(endDate) <= 0)
                {
                    result.Add(reg);
                }
            }

            return result;
        }

        public StaticArray<Registration> GetReport(FIO employee, FIO bride, Date startDate, Date endDate, out string errorMessage)
        {
            errorMessage = "";
            var result = new StaticArray<Registration>();

            if (!DataValidator.IsValidDate(startDate) || !DataValidator.IsValidDate(endDate))
            {
                errorMessage = "Некорректные даты периода";
                return result;
            }

            if (startDate.CompareTo(endDate) > 0)
            {
                errorMessage = "Дата начала периода не может быть позднее даты окончания";
                return result;
            }

            var regsByEmployeeAndPeriod = GetRegistrationsByEmployeeAndPeriod(employee, startDate, endDate);

            for (int i = 0; i < regsByEmployeeAndPeriod.Count; i++)
            {
                Registration reg = regsByEmployeeAndPeriod[i];

                if (_statementManager.SearchByNumber(reg.ActNumber, out Statement stmt, out _))
                {
                    if (stmt.Bride.ToString().Equals(bride.ToString()))
                    {
                        result.Add(reg);
                    }
                }
            }

            return result;
        }

        public bool LoadFromFile(string filename, StatementManager statementManager, out string errorMessage)
        {
            errorMessage = "";

            if (!File.Exists(filename))
            {
                errorMessage = $"Файл {filename} не найден";
                return false;
            }

            _registrations = new StaticArray<Registration>();
            _actNumberTree = new RBTree<int, SinglyLinkedList<int>>();
            _employeeTree = new RBTree<FIO, SinglyLinkedList<int>>();
            _statementManager = statementManager;

            try
            {
                string[] lines = File.ReadAllLines(filename);

                for (int lineNum = 0; lineNum < lines.Length; lineNum++)
                {
                    string line = lines[lineNum];
                    int displayLine = lineNum + 1;

                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length != 4)
                    {
                        errorMessage = $"Строка {displayLine}: Некорректный формат (ожидается 4 поля, получено {parts.Length})";
                        return false;
                    }

                    parts[0] = parts[0].Trim('"');
                    parts[1] = parts[1].Trim('"');
                    parts[2] = parts[2].Trim('"');
                    parts[3] = parts[3].Trim('"');

                    if (!int.TryParse(parts[0], out int actNumber))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректный номер акта '{parts[0]}'";
                        return false;
                    }

                    if (!Date.TryParse(parts[1], out Date regDate))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректная дата '{parts[1]}'";
                        return false;
                    }

                    string serviceType = parts[2];
                    if (!DataValidator.IsValidServiceType(serviceType))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректный вид услуг '{serviceType}'";
                        return false;
                    }

                    if (!FIO.TryParseEmployee(parts[3], out FIO employee))
                    {
                        errorMessage = $"Строка {displayLine}: Некорректное ФИО сотрудника '{parts[3]}'";
                        return false;
                    }

                    if (!statementManager.SearchByNumber(actNumber, out _, out _))
                    {
                        errorMessage = $"Строка {displayLine}: Нарушение целостности - заявление с номером акта {actNumber} не найдено";
                        return false;
                    }

                    if (!AddRegistration(actNumber, regDate, serviceType, employee, out string addError))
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
                    for (int i = 0; i < _registrations.Count; i++)
                    {
                        Registration r = _registrations[i];
                        writer.WriteLine($"\"{r.ActNumber}\";\"{r.RegDate}\";\"{r.ServiceType}\";\"{r.Employee}\"");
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

        public StaticArray<Registration> GetAllRegistrations()
        {
            return _registrations;
        }

        public RBTree<int, SinglyLinkedList<int>> GetActNumberTree()
        {
            return _actNumberTree;
        }

        public RBTree<FIO, SinglyLinkedList<int>> GetEmployeeTree()
        {
            return _employeeTree;
        }

        public string PrintActNumberTree()
        {
            return _actNumberTree.PrintTree();
        }

        public string PrintEmployeeTree()
        {
            return _employeeTree.PrintTree();
        }
    }
}