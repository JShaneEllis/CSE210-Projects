using System;
using System.IO;

// For my creativity I made the menu ask the user if they would like to load saved goals.
// I also added as they exited if they would like to save there goals.

class Program
{
    static void Main(string[] args)
    {        
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}