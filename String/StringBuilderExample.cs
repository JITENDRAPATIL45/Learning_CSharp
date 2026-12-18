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

            //Append (Adding text in the last of string)
            sb.Append(" World");
            Console.WriteLine(sb.ToString());
            
            //Insert (Adding text in given location)
            sb.Insert(6, " C#");
            Console.WriteLine(sb.ToString());

            //Replace (Replacing existing text with given text)
            sb.Replace("C#", "Java");
            Console.WriteLine(sb.ToString());

            //Remove (Remove the text from first given location to second given location)
            sb.Remove(7, 8);
            Console.WriteLine(sb.ToString());

        }
    }
}
