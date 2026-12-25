namespace _03Demo_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter your databse choice: 1.Mysql 2.Oracle 3. MS sql");
                int dbchoice = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory factory = new DatabaseFactory();
                IDatabase someDbObject = factory.GetSomeDataBase(dbchoice);

                Console.WriteLine("Enter data base operation choice 1. Insert 2. update 3. delete");
                int opchoice = Convert.ToInt32(Console.ReadLine());

                switch (opchoice)
                {
                    case 1:
                        someDbObject.Insert();
                        break;
                    case 2:
                        someDbObject.Update();
                        break;
                    case 3:
                        someDbObject.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid Db operation choice");
                        break;
                }

                Console.WriteLine("Do you want to continue? y/n: ");
                string ynchoice = Console.ReadLine().ToLower();
                if (ynchoice == "n")
                {
                    break;
                }
            }
        }
    }

    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }

    public class DatabaseFactory
    {
        public IDatabase GetSomeDataBase(int op)
        {
            IDatabase obj = null;
            switch (op)
            {
                case 1:
                    obj = new MysqlServer();
                    break;
                case 2:
                    obj = new Oracle();
                    break;
                case 3:
                    obj = new MSSqlServer();
                    break;
                default:
                    Console.WriteLine("invalid db choice");
                    break;
            }

            return obj;
        }
    }

    public class MysqlServer : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert done in MySql");
        }
        public void Update()
        {
            Console.WriteLine("upadte done in MySql");
        }
        public void Delete()
        {
            Console.WriteLine("delete done in MySql");
        }
    }

    public class Oracle : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert done in Oracle");
        }
        public void Update()
        {
            Console.WriteLine("upadte done in Oracle");
        }
        public void Delete()
        {
            Console.WriteLine("delete done in Oracle");
        }
    }

    public class MSSqlServer : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert done in MS Sql Db.");
        }
        public void Update()
        {
            Console.WriteLine("upadte done in MS Sql Db.");
        }
        public void Delete()
        {
            Console.WriteLine("delete done in MS Sql Db.");
        }
    }

}
