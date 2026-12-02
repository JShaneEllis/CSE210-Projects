public class Activity
{
    protected string _activityName;
    protected string _description;
    protected int _duration;
    public int Duration => _duration;
    public Activity(string activityName, string description, int duration)
    {
        _activityName = activityName;
        _description = description;
        _duration = duration;
    }
    public string DisplayStartingMessage()
    {
        return $"Welcome to the {_activityName} Activity. \n\n{_description}\n\nThis activity will last for {_duration} seconds. \n\nGet ready to begin!";
    }    
    public string DisplayEndingMessage()
    {
        return $"Well done! You have completed the {_activityName} Activity for {_duration} seconds.";
    }
    public void ShowSpinner(int seconds)
    {
        for (int i = 0; i < seconds; i++)
        {
            Console.Clear();
            Console.Write("|");
            Thread.Sleep(1000);
            Console.Write("\b\b");
            Console.Write("/");
            Thread.Sleep(1000);
            Console.Write("\b\b");
            Console.Write("-");
            Thread.Sleep(1000);
            Console.Write("\b\b");
            Console.Write("\\");
            Thread.Sleep(1000);
            Console.Write("\b\b");
            Console.Write("|");
            Thread.Sleep(1000);
            Console.Write("\b\b");
            Console.Write("/");
        }
    }    
    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Clear();
            Console.Write(i);
            Thread.Sleep(1000);
        }
    }
    
    



}