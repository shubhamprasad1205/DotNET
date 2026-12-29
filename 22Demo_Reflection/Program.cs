using System.Reflection;

namespace _22Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\.Net\CSharpSolution\21Demo_CMathLib\bin\Debug\net10.0\21Demo_CMathLib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] alltype = asmRef.GetTypes();

            for(int i=0; i<alltype.Length; i++)
            {
                Type type = alltype[i];
                //Console.WriteLine(type.FullName);

                MethodInfo[] allmethod = type.GetMethods();

                for (int j = 0; j < allmethod.Length; j++)
                {
                    string methodsignature = "";

                    MethodInfo method = allmethod[j];

                    // System.Int32 Add(
                    methodsignature = methodsignature + method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allParameter = method.GetParameters();

                    for(int k=0; k<allParameter.Length; k++)
                    {
                        ParameterInfo currentParameter = allParameter[k];

                        // System.Int32 Add(System.Int32 x,System.Int32 y,
                        methodsignature = methodsignature + currentParameter.ParameterType.ToString() + " " + currentParameter.Name + ",";

                    }
                    // System.Int32 Add(System.Int32 x,System.Int32 y)
                    methodsignature = methodsignature.TrimEnd(',');
                    methodsignature = methodsignature + ");";
                    Console.WriteLine(methodsignature);
                }


            }
        }
    }
}
