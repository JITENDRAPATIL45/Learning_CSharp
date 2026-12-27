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
            Console.Write("After Sortint the Array: ");
            print(num);

            //reverse
            Array.Reverse(num);
            Console.Write("After Reversing the Array: ");
            print(num);

            //Index of
            int index = Array.IndexOf(num, 8);
            Console.WriteLine("Index of 8 is: " + index);

            //exists 
            bool exists = Array.Exists(num, x => x == 6);
            Console.WriteLine("Is 6 Exist :  " + exists);

            //Find
            int Found = Array.Find(num, x => x > 6);
            Console.WriteLine("Find Greater Then 6: " + Found);

            //FindAll
            int[] founAll = Array.FindAll(num, x => x > 4);
            Console.Write("Find All Of Greator then 4: ");
            print(founAll);

            //copy
            int[] copyArr = new int[num.Length];
            Array.Copy(num, copyArr, num.Length);
            Console.Write("Copy arr:");
            print(copyArr);

            //Clear
            Array.Clear(copyArr, 0, copyArr.Length);
            Console.Write("After Clear Method: ");
            print(copyArr);

            //Resize
            Array.Resize(ref num, 7);
            Console.Write("After Resize : ");
            print(num);

            //foreach
            Console.Write("Printed using ForEach method: ");
            Array.ForEach(num, x => Console.Write(x));

            void print(int[] arr)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + ", ");
                }
                Console.WriteLine();
            }
        }
    }
}


