using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _20Demo_JSON_Serialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 14;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            string filePath2 = @"D:\.Net\CSharpSolution\20Demo_JSON_Serialization\Data\empdata.json";

            FileStream fs = null;

            #region JSON Serialization
            if (File.Exists(filePath2))
            {
                fs = new FileStream(filePath2, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath2, FileMode.Create, FileAccess.Write);
            }

            JsonSerializer.Serialize<Emp>(fs, emp);

            fs.Close();
            Console.WriteLine("Done");
            #endregion

            #region JSON DeSerialization
            if (File.Exists(filePath2))
            {
                fs = new FileStream(filePath2, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }

            Emp e = JsonSerializer.Deserialize<Emp>(fs);

            fs.Close();
            Console.WriteLine($"{e.Id}, {e.Name}, {e.Address}");
            #endregion

        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        [JsonIgnore]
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
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}