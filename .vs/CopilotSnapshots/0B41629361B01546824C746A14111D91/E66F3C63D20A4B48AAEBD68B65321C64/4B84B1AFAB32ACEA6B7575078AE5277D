using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Multithreading
{
    internal class ThreadPool
    {
        static void DoTask(object state)
        {
            Console.WriteLine($"Work Started: {state} thread id {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(2500);
            Console.WriteLine($"Work Complete: {state}");
        }
        public static void Main(string[] args)
        {
            Console.WriteLine("Thread Pool : ");

            System.Threading.ThreadPool.QueueUserWorkItem(DoTask, "Task 1");
            System.Threading.ThreadPool.QueueUserWorkItem(DoTask, "Task 2");
            System.Threading.ThreadPool.QueueUserWorkItem(DoTask, "Task 3");

            Thread.Sleep(3000);
            Console.WriteLine("Main Ended");



        }

    }
}
