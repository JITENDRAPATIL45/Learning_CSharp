using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Multithreading
{
    internal class MultiThreadingExample
    {
        //static void downloadData()
        //{
        //    Console.WriteLine("Downloading Data...");
        //    Thread.Sleep(2500);
        //    Console.WriteLine("Downloading complete... ");
        //}
        //static void ProcessingData()
        //{
        //    Console.WriteLine("Processing Data...");
        //    Thread.Sleep(2500);
        //    Console.WriteLine("Processing complete... ");
        //}
        //static void SavingData()
        //{
        //    Console.WriteLine("Saving Data...");
        //    Thread.Sleep(2500);
        //    Console.WriteLine("saving complete... ");
        //}
        
        static void DoWork(object state)
        {
            Console.WriteLine($"Work Started: {state} thread id {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep( 2500 );
            Console.WriteLine($"Work Complete: {state}");
        }

        public static void Main(string[] args)
        {
            //Thread t1 = new Thread(downloadData);
            //Thread t2 = new Thread(ProcessingData);
            //Thread t3 = new Thread(SavingData);

            //t1.Start();
            //t2.Start();
            //t3.Start();

            //t1.Join();
            //t3.Join();
            //t2.Join();

            ThreadPool.QueueUserWorkItem(DoWork, "Task 1");
            ThreadPool.QueueUserWorkItem(DoWork, "Task 2");
            ThreadPool.QueueUserWorkItem(DoWork, "Task 3");

            Console.WriteLine("Main Ended");

        }
    }
}
