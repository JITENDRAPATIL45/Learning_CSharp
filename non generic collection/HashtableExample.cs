using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace collections
{
    internal class HashtableExample
    {
        

        public static void Main(string[] args)
        {
            //Creating hashtable
            Hashtable ht = new Hashtable();

            //add elements
            ht.Add(1, "Jitu");
            ht.Add(2, "Kundan");
            ht.Add(3, "Kalpesh");

            //add element by key
            ht[4] = "Vaishnavi";

            //display all elements
            Console.WriteLine("All elements: ");
            print(ht);

            //count of items
            Console.WriteLine("\ncount of item: " + ht.Count);
            Console.WriteLine();

            //contains key
            Console.WriteLine("is '1' key exits: " + ht.ContainsKey(1));
            Console.WriteLine();

            //contains value
            Console.WriteLine("is 'Kalpesh' value exits: " + ht.ContainsValue("Kalpesh"));
            Console.WriteLine();

            //access by key
            Console.WriteLine("Access by key: " + ht[1]);
            Console.WriteLine();

            //display all keys
            Console.WriteLine("All Keys: ");
            foreach (var k in ht.Keys)
            {
                Console.WriteLine(k);
            }
            Console.WriteLine();

            //remove the item using keys
            ht.Remove(2);
            Console.WriteLine("\nAfter removing key 2:");
            print(ht);
            Console.WriteLine();

            //clone the Hashtable into another(copy)
            Hashtable htclone = (Hashtable)ht.Clone();
            Console.WriteLine("Clone HashTable: ");
            print(htclone);
            Console.WriteLine();

            //clear all data
            ht.Clear();
            Console.WriteLine("\ncount of item after clear: " + ht.Count);
            Console.WriteLine();

            ht.Add(2, "Swapnil");
            Console.WriteLine("Adding item:");
            print(ht);
            Console.WriteLine();




            void print(Hashtable ht)
            {
                foreach (DictionaryEntry item in ht)
                {
                    Console.WriteLine(item.Key + " : " + item.Value);
                }
            }
        }
    }
}
