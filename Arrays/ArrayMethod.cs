using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    internal class ArrayMethod
    {
        public static void Main(string[] args)
        {
            int[] num = { 1, 8, 6, 4, 2 };

            //Sort
            Array.Sort(num);
            Console.WriteLine("After Sortint the Array");
            print(num);

            //reverse
            Array.Reverse(num);
            Console.WriteLine("After Reversing the Array");
            print(num);





            void print(int[] arr)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.WriteLine(arr[i]);
                }
                Console.WriteLine();

            }
        }

    }
    
}
