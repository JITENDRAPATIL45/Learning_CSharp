using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    internal class ArrayExample
    {
        public static void Main(string[] args)
        {
            int[] marks = {70, 80, 90, 100, 85 };
            Console.WriteLine("Marks in the array:");
            Console.WriteLine("First mark: " + marks[0]);
            Console.WriteLine("Second mark: " + marks[1]);
            Console.WriteLine("Third mark: " + marks[2]);
            marks[3] = 95; // Updating the fourth mark
            Console.WriteLine("Updated fourth mark: " + marks[3]);



            int[] numbers = new int[5];
            numbers[0] = 10;
            numbers[1] = 20;
            numbers[2] = 30;
            numbers[3] = 40;
            numbers[4] = 50;
            Console.WriteLine("Array elements:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }


            //string array
            string[] names = { "Jitendra", "Hitesh", "Kundan" };
            Console.WriteLine("Names in the array:");
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine(names[i]);
            }
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();

            //2d array
            int[,] num2D = new int[2, 3];

            num2D[0, 0] = 10;
            num2D[0, 1] = 20;
            num2D[0, 2] = 30;
            num2D[1, 0] = 40;
            num2D[1, 1] = 50;
            num2D[1, 2] = 60;

            for(int row = 0; row < num2D.GetLength(0); row++)
            {
                for (int col = 0; col < num2D.GetLength(1); col++)
                {
                    Console.Write(num2D[row, col] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
         
        }
    }
}
