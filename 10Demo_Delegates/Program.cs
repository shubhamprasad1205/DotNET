namespace _10Demo_Delegates
{
    //Delegate - type safe method
    public delegate void MyDelegate();
    public delegate void MyDelegate1(string nm);
    public delegate void MyDelegate2(int id);
    
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate del1 = new MyDelegate(show);
            del1.Invoke();

            MyDelegate del2 = new MyDelegate(Hi);
            del2.Invoke();

            MyDelegate1 del3 = new MyDelegate1(Greet);
            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();
            del3.Invoke(name);
            //del3(name);


            MyClass obj = new MyClass();

            MyDelegate del4 = new MyDelegate(obj.Display);
            del4.Invoke();

            MyDelegate del5 = new MyDelegate(MyClass.welcome);
            del5.Invoke();

            MyDelegate2 del6 = new MyDelegate2(obj.Foo);
            del6(1234);


           static void show()
            {
                Console.WriteLine("show");
            }
            static void Hi()
            {
                Console.WriteLine("Hi");
            }
            static void Greet(string name)
            {
                Console.WriteLine($"Hello {name}");
            }
        }

        public class MyClass
        {
            public void Display()
            {
                Console.WriteLine("Display");
            }
            public void Foo(int id)
            {
                Console.WriteLine($"Foo: id: {id}");
            }
            public static void welcome()
            {
                Console.WriteLine("Welcome");
            }
        }
    }
}
