using _33Demo_TableAttribute;
using System.Reflection;

namespace _34Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\.Net\CSharpSolution\32Demo_Employee\bin\Debug\net10.0\32Demo_Employee.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] alltype = asmRef.GetTypes();

            for(int i=0; i<alltype.Length; i++)
            {
                Type type = alltype[i];

                string query = "CREATE TABLE ";

                Attribute[] allTypeAttr = type.GetCustomAttributes().ToArray();

                for(int j=0; j<allTypeAttr.Length; j++)
                {
                    Attribute currentAttr = allTypeAttr[j];
                    
                    if(currentAttr is TableAttribute)
                    {
                        TableAttribute t = currentAttr as TableAttribute;

                        //"CREATE TABLE Emp("
                        query = query + t.TableName + "(";
                    }
                }
                PropertyInfo[] allProperty = type.GetProperties();

                for(int j=0; j<allProperty.Length; j++)
                {
                    PropertyInfo prop = allProperty[j];

                    Attribute[] propAttr = prop.GetCustomAttributes().ToArray();

                    for(int k=0; k<propAttr.Length; k++)
                    {
                        Attribute pAttr = propAttr[k];

                        if(pAttr is ColumnAttribute)
                        {
                            ColumnAttribute c = pAttr as ColumnAttribute;

                            //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"
                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }
                }
                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"
                query = query.TrimEnd(',') + ")";


                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50))"
                Console.WriteLine(query);

                string filePath = @"D:\.Net\CSharpSolution\34Demo_MyORM\SQLqueries\sqlQuery.sql";

                File.WriteAllText(filePath, query);
                Console.WriteLine("done");

            }
        }
    }
}
