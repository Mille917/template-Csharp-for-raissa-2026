using System;

// Exceeding requirements / Creativity note:
// Added adynamic Level-Up and Rank title system that awards a new level every 500 points,
//(Novice Seeker -> Faitful Traveler -> Diligent Disciple -> Covenant Knight -> Eternal Quest Champion)
// and displays a celebration alert whenever the player levels up after recording a goal.

namespace EternalQuest
{
    class Program
{
    static void Main(string[] args)
    {
       GoalManager manager = new GoalManager();
       manager.Start(); 
    }
}
}
