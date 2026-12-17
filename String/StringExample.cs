using System;
using System.Collections.Generic;
using System.Text;

namespace String
{
    internal class StringExample
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("String Example: ");
            Console.WriteLine("================================================================");
            Console.WriteLine();

            string str1 = "  Hello, World!        ";
            string str2 = "hello, World!";

            Console.WriteLine(str1.Equals(str2, StringComparison.OrdinalIgnoreCase));

            //check Length
            Console.WriteLine(str1.Length);

            //Change case
            Console.WriteLine(str1.ToUpper());
            Console.WriteLine(str1.ToLower());

            //Remove speces
            Console.WriteLine(str1.Trim());
            Console.WriteLine(str1.TrimStart());
            Console.WriteLine(str1.TrimEnd());

            //
            Console.WriteLine(str1.Contains("Hello"));

            Console.WriteLine(str1.IndexOf("o")); 
            
            Console.WriteLine(str1.LastIndexOf("o"));

        }
    }
}
