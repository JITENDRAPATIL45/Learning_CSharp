using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Collection
{
    internal class HashSet
    {
        public static void Main(string[] arge)
        {
            HashSet<int> set1 = new HashSet<int>();

            set1.Add(10); 
            set1.Add(20); 
            set1.Add(30);
            set1.Add(10);

            print(set1);

            set1.Remove(20);
            Console.WriteLine("After remove(20) ");
            print(set1);

            Console.WriteLine("Contain 10: " + set1.Contains(10));
            Console.WriteLine("Contain 50: " + set1.Contains(50));

            Console.WriteLine("count of item: " + set1.Count());

            HashSet<int> set2 = new HashSet<int> { 30, 40, 50};

            print(set2);

            HashSet<int> Unionset = new HashSet<int>(set1);
            Unionset.UnionWith(set2);

            Console.WriteLine("Union: ");
            print(Unionset);

            HashSet<int> ex = new HashSet<int>(set1);
            ex.ExceptWith(set2);


            set1.Clear();
            print(set1);

            void print(HashSet<int> set)
            {
                foreach(int i in set)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
