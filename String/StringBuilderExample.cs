using System;
using System.Collections.Generic;
using System.Text;

namespace String
{
    internal class StringBuilderExample
    {
        public static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder("Hello,");

            sb.Append(" World");
            Console.WriteLine(sb.ToString());

            sb.Insert(6, " C#");
            Console.WriteLine(sb.ToString());

            sb.Replace("C#", "Java");
            Console.WriteLine(sb.ToString());

            Console.WriteLine(sb.Capacity);

            sb.Remove(7, 8);
            Console.WriteLine(sb.ToString());



        }
    }
}
