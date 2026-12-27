namespace _08Demo_ImprovedLogger
{
    internal class Program
    {
        static void Main(string[] args)
        {
           while(true)
            {
                Console.WriteLine("Enter your database choice  1. MySql 2. Oracle 3. MS sql");
                int dbchoice = Convert.ToInt32(Console.ReadLine());

                DataBaseFactory factory = new DataBaseFactory();
                Database DbObject = factory.getSomeDatabase(dbchoice);

                Console.WriteLine("Enter operation you want to perform 1.Insert 2.update 3.Delete");
                int opchoice = Convert.ToInt32(Console.ReadLine());

                switch (opchoice)
                {
                    case 1:
                        DbObject.Insert();
                        break;
                    case 2:
                        DbObject.Update();
                        break;
                    case 3:
                        DbObject.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid operation");
                        break;
                }

                Console.WriteLine("Do you want to continue (y/n)");
                string ynchoice = Console.ReadLine().ToLower();
                if (ynchoice == "n")
                {
                    break;
                } 
           }
                
        }

        public abstract class Database
        {
            protected abstract void DoInsert();
            protected abstract void DoUpdate();
            protected abstract void DoDelete();
            protected abstract string GetDatabaseName();


            public Logger _logger = null;

            public Database()
            {
                _logger = Logger.GetLogger();
            }


            public void Insert()
            {
                DoInsert();
                _logger.log($"Insert operation done with {GetDatabaseName()}");
            }
            public void Update()
            {
                DoUpdate();
                _logger.log($"Update operation done with {GetDatabaseName()}");
            }
            public void Delete()
            {
                DoDelete();
                _logger.log($"Delete operation done with {GetDatabaseName()}");
            }

        }

        public class DataBaseFactory
        {
            public Database getSomeDatabase(int op)
            {
                Database obj = null;
                switch (op)
                {
                    case 1:
                        obj = new MySqlServer();
                        break;
                    case 2:
                        obj = new Oracle();
                        break;
                    case 3:
                        obj = new MSSqlServer();
                        break;
                    default:
                        Console.WriteLine("Invalid database choice");
                        break;
                }
                return obj;
            }
        }

        public class MySqlServer : Database
        {
            protected override void DoInsert()
            {
                Console.WriteLine("Insert done in My SQL database");
            }
            protected override void DoUpdate()
            {
                Console.WriteLine("Update done in My SQL database");
            }
            protected override void DoDelete()
            {
                Console.WriteLine("delete done in My SQL database");
            }
            protected override string GetDatabaseName()
            {
                return "MySQL server";
            }
        }

        public class Oracle : Database
        {
            protected override void DoInsert()
            {
                Console.WriteLine("Insert done in Oracle database");
            }
            protected override void DoUpdate()
            {
                Console.WriteLine("Update done in Oracle database");
            }
            protected override void DoDelete()
            {
                Console.WriteLine("delete done in Oracle database");
            }
            protected override string GetDatabaseName()
            {
                return "Oracle server";
            }
        }

        public class MSSqlServer : Database
        {
            protected override void DoInsert()
            {
                Console.WriteLine("Insert done in MS SQL database");
            }
            protected override void DoUpdate()
            {
                Console.WriteLine("Update done in MS SQL database");
            }
            protected override void DoDelete()
            {
                Console.WriteLine("delete done in MS SQL database");
            }
            protected override string GetDatabaseName()
            {
                return "MSSQL server";
            }
        }

        public class Logger
        {
            private static Logger _logger = new Logger();

            private Logger()
            {
                Console.WriteLine("Logger objects gets created");
            }

            public static Logger GetLogger()
            {
                return _logger;
            }

            public void log(string message)
            {
                Console.WriteLine($"Logged {message} at {DateTime.Now.ToString()}");
            }


        }
    } 
}
