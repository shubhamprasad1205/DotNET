namespace _04Demo_Abstract
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter your report choice: 1.PDF, 2.DOCX, 3.EXCEL, 4.JSON, 5.CSV");
                int reportChoice = Convert.ToInt32(Console.ReadLine());

                ReportFactory factory = new ReportFactory();
                Report someReport = factory.getSomeReportObj(reportChoice);

                someReport.GenerateReport();

                Console.WriteLine("Do you wan tot continue? y/n :");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }

    public abstract class Report
    {
        protected abstract void parse();
        protected abstract void validate();
        protected abstract void save();

        public virtual void GenerateReport()
        {
            parse();
            validate();
            save();
        }
    }

    public abstract class specialReport : Report
    {
        protected abstract void revalidate();

        public override void GenerateReport()
        {
            parse();
            validate();
            revalidate();
            save();
        }
    }

    public class ReportFactory
    {
        public Report getSomeReportObj(int ch)
        {
            Report someReport = null;

            switch (ch)
            {
                case 1:
                    someReport = new PDF();
                    break;
                case 2:
                    someReport = new DocX();
                    break;
                case 3:
                    someReport = new Excel();
                    break;
                case 4:
                    someReport = new JSON();
                    break;
                case 5:
                    someReport = new CSV();
                    break;
                default:
                    Console.WriteLine("Invalid report");
                    break;
            }
            return someReport;
        }
    }

    public class PDF : Report
    {
        protected override void parse()
        {
            Console.WriteLine("PDF parsed!");
        }
        protected override void validate()
        {
            Console.WriteLine("PDF validated!");
        }
        protected override void save()
        {
            Console.WriteLine("PDF saved!");
        }

    }
    public class DocX : Report
    {
        protected override void parse()
        {
            Console.WriteLine("DocX parsed!");
        }
        protected override void validate()
        {
            Console.WriteLine("DocX validated!");
        }
        protected override void save()
        {
            Console.WriteLine("DocX saved!");
        }

    }

    public class Excel : Report
    {
        protected override void parse()
        {
            Console.WriteLine("Excel parsed!");
        }
        protected override void validate()
        {
            Console.WriteLine("Excel validated!");
        }
        protected override void save()
        {
            Console.WriteLine("Excel saved!");
        }

    }

    public class JSON : specialReport
    {
        protected override void parse()
        {
            Console.WriteLine("JSON parsed!");
        }
        protected override void validate()
        {
            Console.WriteLine("JSON validated!");
        }
        protected override void revalidate()
        {
            Console.WriteLine("JSON re -validated!");
        }
        protected override void save()
        {
            Console.WriteLine("JSON saved!");
        }

    }

    public class CSV : specialReport
    {
        protected override void parse()
        {
            Console.WriteLine("CSV parsed!");
        }
        protected override void validate()
        {
            Console.WriteLine("CSV validated!");
        }
        protected override void revalidate()
        {
            Console.WriteLine("CSV re -validated!");
        }
        protected override void save()
        {
            Console.WriteLine("CSV saved!");
        }
    }
}
