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

            Console.WriteLine("All elements: ");
            print(list);
            Console.WriteLine();

            Console.Write("Index of last maching element of '18': ");
            Console.WriteLine(list.LastIndexOf(18));
            Console.WriteLine();

            Console.WriteLine("Remove item from '6'");
            list.RemoveAt(6);
            print(list);
            Console.WriteLine();

            Console.WriteLine("Remove element from index 2 to count of 2");
            list.RemoveRange(2, 2);
            print(list);

            void print (ArrayList list)
            {
                foreach (var i in list)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
