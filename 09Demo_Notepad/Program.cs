namespace _09Demo_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Notepad notepad = new Notepad(null);
            //notepad.DoSpellCheck();

            SpellCheckFactory factory = new SpellCheckFactory();

            ISpellCheck englishChecker = factory.getSomeCheckerFactory("en");
            Notepad notepad1 = new Notepad(englishChecker);
            notepad1.DoSpellCheck();

            ISpellCheck germanChecker = factory.getSomeCheckerFactory("gr");
            Notepad notepad2 = new Notepad(germanChecker);
            notepad2.DoSpellCheck();
        }

        public class Notepad
        {
            private ISpellCheck _checker = null;

            public Notepad(ISpellCheck checker)
            {
                if (checker == null)
                {
                    _checker = new EnglishSpellChecker();
                }
                else
                {
                    _checker = checker;
                }
            }
            public void DoSpellCheck()
            {
                _checker.spellCheck();
            }
            public void cut()
            {
                Console.WriteLine("cut");
            }
            public void copy()
            {
                Console.WriteLine("copy");
            }
            public void paste()
            {
                Console.WriteLine("paste");
            }
        }

        public interface ISpellCheck
        {
            void spellCheck();
        }

        public class SpellCheckFactory()
        {
            public ISpellCheck getSomeCheckerFactory(string lang)
            {
                ISpellCheck _somechecker = null;
                switch(lang)
                {
                    case "en":
                        _somechecker = new EnglishSpellChecker();
                        break;
                    case "gr":
                        _somechecker = new germanSpellChecker();
                        break;
                    case "sp":
                        _somechecker = new spanishSpellCheker();
                        break;
                    case "hi":
                        _somechecker = new spanishSpellCheker();
                        break;
                    deafult:
                        _somechecker = new EnglishSpellChecker();
                        break;

                }
                return _somechecker;

            }
        }

        public class EnglishSpellChecker : ISpellCheck
        {
            public void spellCheck()
            {
                Console.WriteLine("English spell chexking done");
            }
        }

        public class germanSpellChecker : ISpellCheck
        {
            public void spellCheck()
            {
                Console.WriteLine("German spell checking done");
            }
        }

        public class spanishSpellCheker : ISpellCheck
        {
            public void spellCheck()
            {
                Console.WriteLine("spanish spell checking done");
            }
        }

        public class HindiSpellChecker : ISpellCheck
        {
            public void spellCheck()
            {
                Console.WriteLine("Hindi spell checking done");
            }
        }
    }
}
