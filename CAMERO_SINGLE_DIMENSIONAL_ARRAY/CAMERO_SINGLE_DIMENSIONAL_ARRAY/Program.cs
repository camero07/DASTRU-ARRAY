using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAMERO_SINGLE_DIMENSIONAL_ARRAY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mary Joyce Camero
            //IT401
            //Activity 1: Single Dimensional Array in Procedural Programming

            //declare array
            string[] sport = new string[7];

            //accept user input
            Console.WriteLine("Enter your 7 favorites sports:");
            for (int idx = 0; idx < sport.Length; idx++)
            {
                sport[idx] = Console.ReadLine();
            }

            Array.Sort(sport);

            //display the array elements
            Console.WriteLine("\nHere is the List of your favorites sports:");

            foreach (string s in sport)
            {
                Console.WriteLine(s);
            }
            Console.ReadKey();

        } 
    }
}
