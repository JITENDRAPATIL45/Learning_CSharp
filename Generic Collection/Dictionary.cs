using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Collection
{
    internal class Dictionary
    {
        public static void Main(string[] args)
        {
            Dictionary<int, string> std = new Dictionary<int, string>();

            std.Add(101, "jitu");
            std.Add(102, "Vaishnavi");

            Console.WriteLine(std[1]);

            foreach(var p in std){
                Console.WriteLine(p);
            }

            Console.WriteLine(std.ContainsKey(101));
        }
    }
}
