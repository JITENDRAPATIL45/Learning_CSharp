using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Collection
{
    internal class AllCollections
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("All Generic Collections: ");
            Console.WriteLine();

            //List Collection
            Console.WriteLine("List Collection");
            List<int> num = new List<int>();

            num.Add(10);
            num.Add(20);
            num.Add(30);

            foreach(int i in num)
            {
                Console.Write(i + " ");
            }

            Console.WriteLine();
            Console.WriteLine();

            //Dictionary Collection
            Console.WriteLine("Dictionary Collection");
            Dictionary<int, string> Std = new Dictionary<int, string>();

            Std.Add(101, "jitendra");
            Std.Add(102, "Kalpesh");
            Std.Add(103, "Hitesh");

            foreach(var i in Std)
            {
                Console.WriteLine("Roll No: " + i.Key + ", Name: " + i.Value);
            }

            Console.WriteLine();

            //HashSet Collection
            Console.WriteLine("HashSet Collection");
            HashSet<int> list = new HashSet<int>();

            list.Add(40);
            list.Add(50);
            list.Add(60);
            list.Add(40);//Ignore duplicate

            foreach (int i in list)
            {
                Console.Write(i + " ");
            }

            Console.WriteLine();
            Console.WriteLine();

            //Stack Collection
            Console.WriteLine("Stack Collection");
            Stack<int> number = new Stack<int>();

            number.Push(10);
            number.Push(20);
            number.Push(30);

            foreach (int i in number)
            {
                Console.Write(i + " ");
            }

        }
    }
}
