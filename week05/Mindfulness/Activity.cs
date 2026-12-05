public class Activity
{
    private string _activityName;
    private string _description;
    private int _duration;
    // public int Duration => _duration;
    public Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
    }
    public string DisplayStartingMessage()
    {
        return $"Welcome to the {_activityName} Activity. \n\n{_description}.\n"; 
    }    
    public int GetDuration()
    {
        Console.Write("How long (in seconds) would you like for you session? ");
        string input = Console.ReadLine();
        Console.Clear();
        Console.WriteLine($"Get ready to begin!");
        _duration = int.Parse(input);
        return _duration;
    }
    public string DisplayEndingMessage()
    {
        Console.WriteLine($"\nWell done!");
        ShowSpinner(5);
        return $"\nYou have completed the {_activityName} Activity for {_duration} seconds.";
    }
    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
    public void ShowSpinner(int seconds)
    {          
        List<string> spinnerChars = new List<string> { "|", "/", "-", "\\" };
    
        for (int i = 0; i < seconds; i++)
        {
            foreach (string spinnerChar in spinnerChars)
            {
                Console.Write(spinnerChar);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }   
}


