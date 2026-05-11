namespace _20260511_InterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IContainer<int> c0 = null;

            Print(c0);    // use

            IntContainer c1 = new IntContainer();   // use

            Print(c1);

            Console.ForegroundColor = ConsoleColor.Green;

            MyContainer c2 = new MyContainer(12);   // use

            c2.Add(-12);
            c2.Add(2);
            c2.Add(132);
            c2.Add(-542);

            Print(c2);

            Console.ForegroundColor = ConsoleColor.Magenta;

            DoubleContainer c3 = new DoubleContainer(5);   // use
            c3.Add(3.14);
            c3.Add(-2.71);
            c3.Add(1.618);

            Print(c3);

            #region --- ===   IComparable demo   === ---

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Student[] students = new Student[]
            {
                new Student("Alice", 20, 3.5),
                new Student("Bob", 22, 3.8),
                new Student("Charlie", 19, 3.2),
                new Student("Test", 29, 3.0)
            };

            Console.WriteLine("Before sorting:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }

            Array.Sort(students);

            Console.WriteLine("After sorting:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }

            #endregion

            List<int> lst1 = new List<int>() { 12, -2, 34, -561 };

            List<int> lst2 = new List<int>(234);

            lst2.Add(12);
            lst2.Add(-12);
            lst2.Add(24);
            lst2.Add(243857);

            // lst2.Add(35.2);

            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine();
            Console.Write("lst1: ");
            for (int i = 0; i < lst1.Count; i++)
            {
                Console.Write($"{lst1[i]} ");
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("lst2: ");
            for (int i = 0; i < lst2.Count; i++)
            {
                Console.Write($"{lst2[i]} ");
            }

            List<int> lst2Copy = new List<int>(lst2);

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("lst2Copy: ");
            for (int i = 0; i < lst2Copy.Count; i++)
            {
                Console.Write($"{lst2Copy[i]} ");
            }

            //            Stack<int> s1 = new Stack<int>(lst1);
            Stack<int> s1 = new Stack<int>();
            for (int i = 0; i < lst1.Count; i++)
            {
                s1.Push(lst1[i]);
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("s1: ");
            while (s1.Count > 0)
            {
                Console.Write($"{s1.Pop()} ");
            }

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine();

            Dictionary<string, string> openWith =
                new Dictionary<string, string>();

            openWith.Add("txt", "notepad.exe");
            openWith.Add("bmp", "paint.exe");
            openWith.Add("dib", "paint.exe");
            openWith.Add("rtf", "wordpad.exe");

            openWith["doc"] = "winword.exe";

            // The indexer throws an exception if the requested key is
            // not in the dictionary.

            string tifValue = "";
            if (openWith.TryGetValue("tif", out tifValue))
            {
                Console.WriteLine("For key = \"tif\", value = {0}.", tifValue);
            }
            else
            {
                Console.WriteLine("Key = \"tif\" is not found.");
            }

            string bmpValue = "";
            if (openWith.TryGetValue("bmp", out bmpValue))
            {
                Console.WriteLine("For key = \"bmp\", value = {0}.", bmpValue);
            }
            else
            {
                Console.WriteLine("Key = \"bmp\" is not found.");
            }
        }

        static void Print<T>(IContainer<T> c)
        {
            // c - інтерфейсне посилання
            if (c == null)
            {
                Console.WriteLine("<<<   Empty   >>>");

                return;
            }

            for (int i = 0; i < c.Count; i++)
            {
                //Console.Write($"{c.GetItem(i)} ");
                Console.Write($"{c[i]} ");
            }
            Console.WriteLine();
        }
    }
}
