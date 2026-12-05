public class BreathingActivity : Activity
{
    public BreathingActivity(string activityName, string description )  : base(activityName, description)
    {
        Start();
    }
    public void Start()
    {
        Console.Clear();
        Console.WriteLine(DisplayStartingMessage());
        int duration = GetDuration();
        ShowSpinner(5);
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);
        while (DateTime.Now < endTime)
        {  
            Console.Write("\nBreathe in...");
            ShowCountdown(4);
            Console.Write("\nBreathe out...");
            ShowCountdown(6);
            Console.WriteLine();
        }
        string end = DisplayEndingMessage();
        Console.WriteLine(end);
        ShowSpinner(5);
    }
}
