using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    internal class JaggedArray
    {
        static void Main(string[] args)
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 1, 2, 3 };
            jaggedArray[1] = new int[] { 4, 5 };
            jaggedArray[2] = new int[] { 6, 7, 8, 9 };
            for(int row =0; row < jaggedArray.Length; row++){
                for (int col = 0; col < jaggedArray[row].Length; col++)
                {
                    Console.WriteLine(jaggedArray[row][col]);
                }
            }
        }
    }
}
