using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Collection
{
    internal class Stack
    {
        public static void Main(string[] args)
        {
            Stack<int> num = new Stack<int>();

            num.Push(101);
            num.Push(102);
            num.Push(103);

            Console.WriteLine("All elements: ");
            foreach(int n in num)
            {
                Console.WriteLine(n);
            }

            int number = num.Pop();
            Console.WriteLine("Remove Item: " + number);

            Console.WriteLine("Top item: " + num.Peek());
        }
    }
}
