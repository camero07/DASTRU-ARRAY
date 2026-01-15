using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAMERO_Single_Dimensional_Array_of_Objects_in_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declare and create 2D array of sport objects
            Sports[,] sports = new Sports[2, 2];

            Console.ForegroundColor = ConsoleColor.Yellow;
            //Assign IndividualSport objects to the first row of the array
            sports[0, 0] = new IndividualSports("24-20023", "Khert", "TEAM A");
            sports[0, 1] = new IndividualSports("24-23223", "Mary", "TEAM B");
            //Assign IndividualSport objects to the second row of the array
            sports[1, 0] = new TeamSports("22-200223", "Cherili", "12");
            sports[1, 1] = new TeamSports("23-200231", "Mylene", "6");

            //Outer loop to iterate through rows
            for (int n = 0; n < sports.GetLength(0); n++)
            {
                //Inner loop to iterate through rows
                for (int m = 0; m < sports.GetLength(1); m++)
                {
                    sports[n, m].DisplayInfo();//Call DisplayInfo methof for each Sports object
                }
                
            }
            Console.ReadKey();

        }
    }
}
