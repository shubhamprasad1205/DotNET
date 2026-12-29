using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace _18Demo_BinarySerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "raju";
            emp.Address = "Pune";

            string path = @"D:\.Net\CSharpSolution\18Demo_BinarySerialization\Data\empdata.txt";

            FileStream fs = null;

            #region serialize
            //if (File.Exists(path))
            //{
            //    fs = new FileStream(path, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            //}

            //BinaryFormatter bf = new BinaryFormatter();

            //bf.Serialize(fs, emp);
            //fs.Close();
            //Console.WriteLine("Done");

            #endregion

            #region deserialize
            if (File.Exists(path))
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File not found");
            }

            BinaryFormatter bf = new BinaryFormatter();
            Emp e = bf.Deserialize(fs) as Emp;
            fs.Close();
            Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, Address: {e.Address}");
            #endregion

        }

        [Serializable]
        public class Emp
        {
            private int _Id;
            [NonSerialized]
            private string _Name;
            private string _Address;

            public string Address
            {
                get { return _Address; }
                set { _Address = value; }
            }

            public string Name
            {
                get { return _Name; }
                set { _Name = value; }
            }

            public int Id
            {
                get { return _Id; }
                set { _Id = value; }
            }

        }
    }
}
