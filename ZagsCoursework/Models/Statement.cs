namespace ZagsCoursework.Models
{
    public class Statement
    {
        public int ActNumber; // Номер акта (ключ для ХТ)
        public FIO Groom;
        public FIO Bride;

        public Statement(int actNumber, FIO groom, FIO bride)
        {
            ActNumber = actNumber;
            Groom = groom;
            Bride = bride;
        }

        public override string ToString()
        {
            return $"{ActNumber};{Groom};{Bride}";
        }
    }
}