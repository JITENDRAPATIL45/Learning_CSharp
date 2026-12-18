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

            string str1 = "  Hello, World!  ";
            string str2 = "hello, World!";

            Console.WriteLine(str1.Equals(str2, StringComparison.OrdinalIgnoreCase));

            //check Length
            Console.WriteLine(str1.Length);

            //Change case
            Console.WriteLine(str1.ToUpper());
            Console.WriteLine(str1.ToLower());

            //Remove speces from start and end
            Console.WriteLine(str1.Trim());

            //Remove speces from start 
            Console.WriteLine(str1.TrimStart());

            //Remove speces from end
            Console.WriteLine(str1.TrimEnd());

            //Is String cantain the passing value
            Console.WriteLine(str1.Contains("Hello"));

            //Finding index of passing first element
            Console.WriteLine(str1.IndexOf("o"));

            //Finding index of passing last element
            Console.WriteLine(str1.LastIndexOf("o"));

            //insert Method
            Console.WriteLine(str1.Insert(str1.Length, str2));            
        }        
    }
}
