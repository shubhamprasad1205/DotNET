namespace _12Demo_Events
{
    public delegate void MyResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            student._Pass += new MyResultHandler(student.Pass_stud);
            student._fail += new MyResultHandler(student.Fail_stud);

            student._Pass += student.EmailResult;
            student._fail += student.SmsResult;

            Console.WriteLine("Enter your marks : ");
            student.marks = Convert.ToInt32(Console.ReadLine());

            student.NotifyResult(student.marks);

        }

        public class Student
        {
            public event MyResultHandler _Pass;
            public event MyResultHandler _fail;
            private int _Marks;

            public int marks
            {
                get { return _Marks; }
                set { _Marks = value; }
            }

            public void NotifyResult(int marks)
            {
                if (marks > 40)
                {
                    _Pass?.Invoke(marks);
                }
                else
                {
                    _fail?.Invoke(marks);
                }
            }

            public void Pass_stud(int marks)
            {
                Console.WriteLine($"Congratulations you have passed with {marks} marks");
            }
            public void Fail_stud(int marks)
            {
                Console.WriteLine($"oops you failed with {marks} marks");
            }
            public void EmailResult(int marks)
            {
                Console.WriteLine($"Email send: you got {marks} marks");
            }
            public void SmsResult(int marks)
            {
                Console.WriteLine($"Email send: you got {marks} marks");
            }
        }
    }
}
