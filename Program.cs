namespace Less_projects
{
    struct MyDate
    {
        public int year;
        public int month;
        public int day;

        public MyDate(int y, int m, int d)
        {
            year = y;
            month = m;
            day = d;
        }
    }

    class ForeignPassport
    {
        private string number;
        private string name;
        private MyDate date;

        public ForeignPassport(string num, string n, MyDate d)
        {
            number = num;
            name = n;
            date = d;
        }

        public override string ToString()
        {
            return $"Номер: {number}\nВласник: {name}\nДата: {date.day}.{date.month}.{date.year}";
        }
    }

    internal class Program
    {
        static ForeignPassport MakePassport(string n, string name, MyDate d)
        {
            return new ForeignPassport(n, name, d);
        }

        static void Main(string[] args)
        {
            MyDate d = new MyDate(2020, 9, 12);
            ForeignPassport p = MakePassport("AA123", "Ivanov", d);
            Console.WriteLine(p);
        }
    }
}