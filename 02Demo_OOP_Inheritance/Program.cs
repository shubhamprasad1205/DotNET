namespace _02Demo_OOP_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DerivedClass dobj = new DerivedClass();
            //dobj.show();
            //dobj.greet("John");

            //BaseClass bobj = new BaseClass();
            //bobj.show();
            //bobj.greet("jack");

            BaseClass bobj2 = new DerivedClass();
            bobj2.show();
            bobj2.greet("rosh");

        }
    }

    public class BaseClass
    {
        public void show()
        {
            Console.WriteLine("show from base class");
        }
        public virtual void greet(string name)
        {
            Console.WriteLine($"Hello {name}");
        }
    }

    public class DerivedClass : BaseClass
    {
        public new void show()
        {
            Console.WriteLine("show from derived class");
        }

        public override void greet(string name)
        {
            Console.WriteLine($"hello {name}, i am dervied");
        }
    }
}
