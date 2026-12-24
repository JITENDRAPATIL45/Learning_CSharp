using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace collections
{
    internal class ArrayListExample
    {
        public static void Main(string[] arge) 
        {
            //creating arraylist
            ArrayList list = new ArrayList();


            //add element to arraylist
            list.Add("Jitu");
            list.Add(45);
            list.Add(true);
            list.AddRange(new object[] { "Kundan", 18, false, 18 });

            foreach (var i in list)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine(list.LastIndexOf(18));
            list.RemoveAt(6);
            foreach (var i in list)
            {
                Console.WriteLine(i);
            }
        }
    }
}
