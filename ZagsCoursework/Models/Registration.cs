namespace ZagsCoursework.Models
{
    public class Registration
    {
        public int ActNumber; // Номер акта (связь с Statement.ActNumber, не уникальный)
        public Date RegDate; // Дата регистрации
        public string ServiceType; // Вид услуг
        public FIO Employee; // Сотрудник (ключ для КЧ №2)

        public Registration(int actNumber, Date regDate, string serviceType, FIO employee)
        {
            ActNumber = actNumber;
            RegDate = regDate;
            ServiceType = serviceType;
            Employee = employee;
        }

        public override string ToString()
        {
            return $"{ActNumber};{RegDate};{ServiceType};{Employee}";
        }
    }
}