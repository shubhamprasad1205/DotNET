using System.Net.Http.Headers;
using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;

namespace _16Demo_Genericc
{
    public delegate void Myhandler<T>(T x);
    public delegate R Myhandler2<P, Q, R, S>(P T1, Q T2, R T3, S T4);

    public delegate void Myhandler3<A, B, C, D>(in A T1,in B T2,in C T3,out D T4);
    internal class Program
    {
        static void Main(string[] args)
        {
            Demo demo = new Demo();

            //optional
            //demo.Greet("Home", "Lander");

            ////positional
            //demo.Greet("SALMON", "BOI", "NYC");

            ////Keyword
            //demo.Greet(city: "Mumbai", lnm: "raju",fnm: "bhai");

            //Myhandler<string> del = new Myhandler<string>(demo.show);
            //del.Invoke("Hit Man");

            //Myhandler2<int, string, bool, double> del2 = new Myhandler2<int , string , bool, double>(demo.Display);
            //bool result = del2(11, "hitman", true, 11.11);
            //Console.WriteLine($"result: {result}");

            int m1 = 10, m2 = 20, m3 = 30;
            int avg = 0;
            Myhandler3<int, int, int, int> del3 = new Myhandler3<int, int, int, int>(demo.Calculate);
            del3(in m1, in m2, in m3, out avg);
            Console.WriteLine($"Average: {avg}");
 
            Emp emp1 = new Emp();
            emp1.Id = 11;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "NYC";

            Emp emp2 = new Emp();
            emp2.Id = 12;
            emp2.Name = "Hugh Grant";
            emp2.Address = "New Jersey";

            Emp emp3 = new Emp();
            emp3.Id = 13;
            emp3.Name = "Tom Ellise";
            emp3.Address = "London";

            Books book1 = new Books();
            book1.Author = "Amish";
            book1.Title = "Immortals of Meluha";

            Books book2 = new Books();
            book2.Author = "Yashwant Kanetkar";
            book2.Title = "Let Us C++";

            //List<Emp> emps = new List<Emp>();
            //emps.Add(emp1);
            //emps.Add(emp2);
            //emps.Add(emp3);

            //for(int i=0; i<emps.Count; i++)
            //{
            //    Console.WriteLine(emps[i].GetEmpDetails());
            //}

            //List<Books> allBooks = new List<Books>();
            //allBooks.Add(book1);
            //allBooks.Add(book2);

            //foreach(Books book in allBooks)
            //{
            //    Console.WriteLine(book.GetBookDetails()); 
            //}
        }


        public class Demo
        {
            public void show<T>(T arg)
            {
                Console.WriteLine($"Show: {arg}");
            }

            public R Display<P, Q, R, S>(P x1, Q x2, R x3, S x4)
            {
                Console.WriteLine($"Display: {x1} {x2} {x4}");
                return x3;
            }

            public void Calculate<A, B, C, D>(in A m1, in B m2, in C m3, out D avg)
            {
                Console.WriteLine($"marks1: {m1}, marks2: {m2}, marks3: {m3}");
                avg = (D)(((dynamic)m1 + (dynamic)m2 + (dynamic)m3) / 3);

            }

            public void Greet(string fnm, string lnm, string city = "Pune")
            {
                Console.WriteLine($"Hello, {fnm} {lnm}, from {city}!!!");
            }


        }
        public class Emp
        {
            private int _Id;
            private string _Name;
            private string _Address;

            public string Address
            { 
                get { return _Address; }
                set { _Address = value; }
            }


            public string Name
            {
                get { return _Name; }
                set { _Name = value; }
            }


            public int Id
            {
                get { return _Id; }
                set { _Id = value; }
            }

            public string GetEmpDetails()
            {
                return $"Id: {Id}, Name: {Name}, Address {Address}";
            }

        }

        public class Books
        {
            private string _BookAuthor;
            private string _BookTitle;

            public string Title
            {
                get { return _BookTitle; }
                set { _BookTitle = value; }
            }

            public string Author
            {
                get { return _BookAuthor; }
                set { _BookAuthor = value; }
            }

            public string GetBookDetails()
            {
                 return $"Book Author: {_BookAuthor}, Book Title: {_BookTitle}";
            }

        }
    }
}
