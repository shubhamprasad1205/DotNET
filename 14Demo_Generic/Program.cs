using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates;

namespace _14Demo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            cMath cmath = new cMath();

            #region pass by reference
            //int p = 10, q = 20;
            //Console.WriteLine($"Before swapping: P = {p}, Q = {q}");
            //cmath.swap(ref p, ref q);
            //Console.WriteLine($"After swapping: P = {p}, Q = {q}"); 
            #endregion

            #region Generic, pass by refernece
            //int p = 10, q = 20;
            //Console.WriteLine($"Before swapping: p = {p}, q = {q}");
            //cmath.swap<int>(ref p, ref q); 
            //Console.WriteLine($"After swapping: P = {p}, Q = {q}");
            #endregion

            #region Dynamic type
            //int n1 = 15, n2 = 25;
            //int sum = cmath.Add<int>(n1, n2);
            //Console.WriteLine($"sum is = {sum}");
            #endregion

            #region IN and OUT
            //double r = 5, area = 0, circumference = 0;
            //cmath.Calculate(in r, out area, out circumference);
            //Console.WriteLine($"with radius{r}, Area = {area}, circumference = {circumference}");
            #endregion

            #region Tuples
            //string name = "rohit/sharma";
            //var (fnm, lnm) = cmath.GetName(name);
            //Console.WriteLine($"Hello, {fnm} {lnm} !");
            #endregion

            #region Params keyword demo
            //string[] nm = new string[] { "Tom", "JAck"};
            //cmath.GreetPlayers(10,nm);
            cmath.GreetPlayers(10,"Tom");
            cmath.GreetPlayers(20,"Tom", "Jack");
            cmath.GreetPlayers(30,"Tom", "Jack", "David");


            #endregion


        }
        public class cMath
        {
            #region pass by refernce
            //public void swap(ref int x, ref int y)
            //{
            //    int temp;
            //    temp = x;
            //    x = y;
            //    y = temp;
            //} 
            #endregion

            #region Generic, pass by refernece
            //Public void swap<T>(ref T x, ref T y)
            //{
            //    T temp;
            //    temp = x;
            //    x = y;
            //    y = temp;
            //}

            #endregion

            #region Dynamic type
            public T Add<T>(T x, T y)
            {
                dynamic x1 = x;
                dynamic y1 = y;
                return x1 + y1;
            }
            #endregion

            #region IN and OUT
            public void Calculate(in double radius, out double area, out double circumference)
            {
                area = 3.14 * radius * radius;
                circumference = 2 * 3.14 * radius;
            }
            #endregion

            #region Tuples
            public (string fnm, string lnm) GetName(string fullname)
            {
                string[] names = fullname.Split("/");
                string firstNAme = names[0];
                string lastNAme = names[1];
                return (firstNAme, lastNAme);

                //return names;
            }
            #endregion

            public void GreetPlayers(int x, params string[] player_names)
            {
                Console.WriteLine($"X = {x}");
                for (int i = 0; i < player_names.Length; i++)
                {
                    Console.WriteLine($"Hello, {player_names[i]} !");
                }
            }
        }
    }
}
