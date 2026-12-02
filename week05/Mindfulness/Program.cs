using System;

class Program
{
    static void Main(string[] args)
    {
        Activity a1 = new Activity("Mindfulness", "This activity will help you relax and focus on the present moment.", 2);
        Console.WriteLine(a1.DisplayStartingMessage());
        a1.ShowSpinner(a1.Duration);
        Console.WriteLine(a1.DisplayEndingMessage());
        a1.ShowCountdown(5);
    }
}