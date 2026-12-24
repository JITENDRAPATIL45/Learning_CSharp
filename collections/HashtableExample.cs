using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace collections
{
    internal class HashtableExample
    {
        void print(Hashtable ht)
        {
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }
        }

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
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            //count of items
            Console.WriteLine("\ncount of item: " + ht.Count);

            //contains key
            Console.WriteLine("is key exits: " + ht.Contains(1));

            //contains value
            Console.WriteLine("is value exits: " + ht.ContainsKey(3));

            //access by key
            Console.WriteLine("Access by key: " + ht[1]);

            //display all keys
            Console.WriteLine("All Keys: ");
            foreach (var k in ht.Keys)
            {
                Console.WriteLine(k);
            }

            //remove the item using keys
            ht.Remove(2);
            Console.WriteLine("\nAfter removing key 2:");
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            //clone the Hashtable into another(copy)
            Hashtable htclone = (Hashtable)ht.Clone();
            Console.WriteLine("Clone HashTable: ");
            foreach (DictionaryEntry item in htclone)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            //clear all data
            ht.Clear();
            Console.WriteLine("\ncount of item: " + ht.Count);

            ht.Add(2, "Swapnil");
        }
    }
}
