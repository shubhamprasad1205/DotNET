namespace _07Demo_InterfaceImplementation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region implicit way
            //int a = 10;
            //int b = 20;
            //CMath cmath = new CMath();
            //Console.WriteLine($"add: {cmath.Add(a,b)}, sub: {cmath.sub(a,b)}, mul: {cmath.Mul(a,b)}");
            #endregion


            //Explicit way of implementation
            Ilogger obj = new CMath();
            obj.Log("hello");

            CMath cmath = new CMath();

            IX xobj = new CMath();
            Console.WriteLine($"Add = {xobj.Add(2, 3)}, Sub= {xobj.sub(5, 2)}");
            
            IY yobj = new CMath();
            Console.WriteLine($"Add = {yobj.Add(3, 2)}, Mul= {yobj.Mul(5, 2)}");

        }

        public interface Ilogger
        {
            public void Log(string message);
            //{
            //    Console.WriteLine($"Log: {message}");
            //}
        }

        public interface IX
        {
            int Add(int a, int b);
            int sub(int a, int b);
        }

        public interface IY
        {
            int Add(int a, int b);
            int Mul(int a, int b);
        }

        #region implicit way
        //public class CMath : IX, IY
        //{
        //    public int Add(int a, int b)
        //    {
        //        return a + b;
        //    }
        //    public int sub(int a, int b)
        //    {
        //        return a - b;
        //    }
        //    public int Mul(int a, int b)
        //    {
        //        return a * b;
        //    }
        #endregion

        //Explicit way of implementation
        public class CMath : IX, IY, Ilogger
        {
            int IX.Add(int a, int b)
            {
                return a + b;
            }
            int IX.sub(int a, int b)
            {
                return a - b;
            }
            int IY.Add(int a, int b)
            {
                return a + b + 10;
            }
            int IY.Mul(int a, int b)
            {
                return a * b;
            }
            void Ilogger.Log(string message)
            {
                Console.WriteLine($"CMath : Log- {message}");
            }
    }
}
}
