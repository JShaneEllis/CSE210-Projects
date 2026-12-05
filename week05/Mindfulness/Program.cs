using System;

class Program
{
    static void Main(string[] args)
    {
        string choice = "";
        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Welcome to the Mindfulness Program!");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Please select an option (1-4): ");
            choice = Console.ReadLine();
            
            if (choice == "1")
            {
                BreathingActivity breathingActivity = new BreathingActivity("Breathing", "This activity will help you relax by guiding you through slow breathing. \nClear your mind and focus on your breath.");
            }
            if (choice == "2")
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity("Reflecting", "This activity will help you reflect on times of struggle or challenge.");
            }
            if (choice == "3")
            {
                ListingActivity listingActivity = new ListingActivity("Listing", "This activity will help you reflect on the good things in your life\n by having you list as many things as you can in a certain area.");    
            }
            if (choice == "4")
            {
                Console.WriteLine("\nThank you for using the Mindfulness Program. GoodBye!\n");
            }
        }
    }  
}
