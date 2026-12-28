namespace _11Demo_MulticastDelegate
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFuntions obj = new AnnualFuntions();

            Console.WriteLine("is there any special guest (y/n) ");
            string ans = Console.ReadLine();

            //multicast Delegate
            MyEventHandler del = new MyEventHandler(obj.welcome);

            del += obj.Host;
            del += obj.Guest;

            if(ans == "y")
            {
                del += obj.SpeciaGuest;
            }
            else
            {
                del -= obj.SpeciaGuest;
            }

            del += obj.DancePerformance;
            del += obj.DinnerParty;
            del += obj.GoodBye;
            del += obj.packup;

            del();
        }

        public class AnnualFuntions
        {
            public void welcome()
            {
                Console.WriteLine("Welcome, Everyone! ");
            }
            public void Host()
            {
                Console.WriteLine("This is event details: ");
            }
            public void Guest()
            {
                Console.WriteLine("Guest: blah blah blah");
            }
            public void SpeciaGuest()
            {
                Console.WriteLine("Special Guest: blah blah blah");
            }
            public void DancePerformance()
            {
                Console.WriteLine("western Dance ");
            }
            public void DinnerParty()
            {
                Console.WriteLine("Dosa bana hai");
            }
            public void GoodBye()
            {
                Console.WriteLine("Good bye !!!!");
            }
            public void packup()
            {
                Console.WriteLine("finally ");
            }
        }
    }
}
