using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> _activity = new List<Activity>();

        Running running = new Running("Running", "09 Dec 2026", 30, 3);
        _activity.Add(running);
        Cycling cycling = new Cycling("Cycling", "10 Dec 2026", 25, 10);
        _activity.Add(cycling);
        Swimming swimming = new Swimming("Swimming", "08 Dec 2026", 40, 10);
        _activity.Add(swimming);

        Console.Clear();
        foreach (Activity a in _activity)
        {
            string detail = a.GetSummary();
            Console.WriteLine($"{detail}");
        }

        
    }
}