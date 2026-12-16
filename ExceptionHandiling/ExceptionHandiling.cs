using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionHandiling
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(String message) : base(message)
        {
        }
    }

    internal class ExceptionHandiling
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exception Handeling: ");

            try
            {
                int a = 10;
                int b = 0;
                int result = a / b;

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally Executed anyway. ");
            }

            Console.WriteLine();

            try
            {
                int[] arr = new int[2];
                Console.WriteLine(arr[5]);
            }
            catch(IndexOutOfRangeException Ex)
            {
                Console.WriteLine("Error: " + Ex.Message);

            }
            catch (Exception)
            {
                Console.WriteLine("Genral error");
            }

            try
            {
                int age = -5;
                if(age < 0)
                {
                    throw new InvalidAgeException("Age cannot be negative");
                }
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        }
    }
}
