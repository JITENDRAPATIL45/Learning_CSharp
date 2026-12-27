using System;
using System.Collections.Generic;
using System.Text;

namespace Recursion
{
    internal class Factoreal
    {
        int fact(int n)
        {
            if (n <= 0)
            {
                return 1;
            }
            return n * fact(n - 1);
        }
        public static void Main(string[] arge)
        {
            Factoreal f = new Factoreal();
            Console.WriteLine("Factoreal of 5 is: " + f.fact(5));
        }
    }
}

