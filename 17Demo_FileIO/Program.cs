namespace _17Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\\.Net\\CSharpSolution\\17Demo_FileIO\\Data\MyData.txt";

            FileStream fs = null;

            //#region streamwriter
            //if (File.Exists(path))
            //{
            //    fs = new FileStream(path, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            //}

            //StreamWriter writer = new StreamWriter(fs);
            //writer.WriteLine("Hello Good Morning ");
            //writer.WriteLine("this is file io demo");

            //writer.Flush();
            //writer.Close();
            //fs.Close();

            //Console.WriteLine("done");
            #endregion

            #region streamreader
            if (File.Exists(path))
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exists");
            }

            StreamReader reader = new StreamReader(fs);
            string data = reader.ReadToEnd();

            reader.Close();
            fs.Close();

            Console.WriteLine(data);
            #endregion
        }
}
