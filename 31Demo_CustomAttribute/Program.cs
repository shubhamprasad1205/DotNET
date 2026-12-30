using _29Demo_CompanyAttribute;
using System.Data.Common;
using System.Reflection;
using System.Runtime.Serialization;
namespace _31Demo_CustomAttribute
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\.Net\CSharpSolution\30Demo_EmpLib\bin\Debug\net10.0\30Demo_EmpLib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] alltype = asmRef.GetTypes();

            for(int i=0; i<alltype.Length; i++)
            {
                Type type = alltype[i];

                Attribute[] allAttribute = type.GetCustomAttributes().ToArray();

                for(int j=0; j<allAttribute.Length; j++)
                {
                    Attribute attr = allAttribute[j];
            
                    if (attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Type {type.FullName} is serializable");
                    }
                    if(attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"This type {type.FullName} is developed and belonged to {c.CompanyName}");
                    }
                }

                PropertyInfo[] allProperties = type.GetProperties();

                for(int j=0; j<allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];

                    Attribute[] allAttributes = prop.GetCustomAttributes().ToArray();

                    for (int k=0; k<allAttributes.Length; k++)
                    {
                        Attribute attr = allAttributes[k];

                        if(attr is DeveloperAttribute)
                        {
                            DeveloperAttribute d = attr as DeveloperAttribute;
                            Console.WriteLine($"developer name: {d.DeveloperName}");
                        }
                    }
                }
            }

        }
    }
}
