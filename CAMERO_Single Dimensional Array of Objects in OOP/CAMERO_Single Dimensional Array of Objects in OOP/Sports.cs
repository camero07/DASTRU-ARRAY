using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace CAMERO_Single_Dimensional_Array_of_Objects_in_OOP
{
    internal class Sports
    {
        //Properties for this class
        public string TeamID { get; set; }
        public string Name { get; set; }

        //Constructor to initialize TeamID and Name
        public Sports(string teamid, string name)
        {
            TeamID = teamid;
            Name = name;
        }
        //Virtual method thatcan be override by derived class
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Team ID  : {TeamID}");
            Console.WriteLine($"Name: {Name}");
        }
    }

    class IndividualSports : Sports
    {
        //Property to store the team name
        public string TeamName { get; set; }
        //Constructor that  clasa base class constructor 
        public IndividualSports(string teamid, string name, string teamname) : base(teamid, name)
        {
            TeamName = teamname;
        }
        //Override the DisplayInfo method
        public override void DisplayInfo()
        {
            Console.WriteLine("\n-----Sports Details-----");
            Console.WriteLine($"TeamName: {TeamName}");
            base.DisplayInfo();
        }
    }
    class TeamSports : Sports
    {
        public string NumberofPlayer { get; set; } //Property to store the NumberOfPlayer
        //Construtor that initialize 
        //Call the base class constructor
        public TeamSports(string teamid, string name, string numberofplayer) : base(teamid, name)
        {
            NumberofPlayer = numberofplayer;
        }
        public override void DisplayInfo() //Override DisplyInfo method
        {
            Console.WriteLine("\n-----TeamSports Details-----");
            Console.WriteLine($"NumberOfTeam: {NumberofPlayer}");
            base.DisplayInfo();//Call the base class DisplayInfo method
        }
    }
}



