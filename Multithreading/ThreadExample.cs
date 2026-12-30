using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Multithreading
{
    internal class ThreadExample
    {
        static void Print()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Number: {i}");
                Thread.Sleep(1000);
            }
        }

        public static void Main(string[] args)
        {
            Thread t1 = new Thread(Print);
            t1.Start();
            Console.WriteLine(" ");

        }
    }
}
