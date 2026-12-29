using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _19Demo_xmlSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 14;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            string filePath = @"D:\.Net\CSharpSolution\19Demo_xmlSerialization\Data\empdata.xml";

            FileStream fs = null;

            #region XML Serialization
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            ////Type type_obj = emp.GetType();
            ////XmlSerializer xs = new XmlSerializer(type_obj);

            //XmlSerializer xs = new XmlSerializer(typeof(Emp));
            //xs.Serialize(fs, emp);

            //fs.Close();
            //Console.WriteLine("Done");
            #endregion


            #region XMl DeSerialization
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }


            XmlSerializer xs = new XmlSerializer(typeof(Emp));
            // Model Binding
            Emp e = xs.Deserialize(fs) as Emp;

            fs.Close();
            Console.WriteLine($"{e.Id}, {e.Name}, {e.Address}"); 
            #endregion

        }


    }

    public class Emp
    {
        public int _Id;
        public string _Name;
        public string _Address;

        [XmlIgnore]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        [XmlIgnore]
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
