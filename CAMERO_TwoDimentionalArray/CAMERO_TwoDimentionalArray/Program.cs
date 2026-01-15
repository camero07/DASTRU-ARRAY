using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAMERO_TwoDimentionalArray
{
    internal class Program
    {
        //MARY JOYCE CAMERO
        //IT401P
        //ACTIVITY 3: Two-Dimensional Array
        static void Main(string[] args)
        {
            //Initialize 2D Array
            string[,] shape = new string[3, 3]
            {
                {" Circle", "   Square","  Heart"},
                {" Diamond", "  Star", "    Octagon" },
                {" Pentagon", " Cross", "   Triangle" }
               
            };
            
            //Display the shape in the two-dimentional array
            Console.WriteLine("      Types of Square.");
            Console.WriteLine();
            Console.WriteLine("------------------------------");
           for (int n = 0;  n < shape.GetLength(0); n++) //Iterate through rows
            {
                Console.Write("R" + n + "/");
                for (int m = 0;  m < shape.GetLength(1); m++) //Iterate through colums
                {
                    Console.Write(shape[n, m] + " "); //Print each shape
                }
                Console.WriteLine(); //New LIne for each rows
            }
           Console.ReadKey();
        }
    }
}
