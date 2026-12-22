using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionHandiling
{
    public class UnderAgeException : Exception
    {
        public UnderAgeException(string message) : base (message) 
        { 
        }
    }


    internal class ExceptionHandilingExample
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Example : ");
            Console.WriteLine();
            

            try
            {
                Console.Write("Enter your age: ");
                int age = int.Parse(Console.ReadLine());
                if (age <= 18) 
                {
                    throw new UnderAgeException("You are Under age ");
                }
            }
            catch (UnderAgeException ex) 
            { 
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("This is Finally Block it runs anyway ");
            }
        }
    }
}
