public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "List as many things as you can that you are grateful for.",
        "List as many personal strengths as you can.",
        "List as many people who have positively influenced your life.",
        "List as many accomplishments you are proud of.",
        "List as many things that bring you joy."
    };

    public ListingActivity(string name, string description ) : base(name, description)
    {
        Start();
    }
    public void Start()
    {
        Console.Clear();
        Console.WriteLine(DisplayStartingMessage());
        int duration = GetDuration();
        ShowSpinner(5);
        Random random = new Random();
        string prompt = _prompts[random.Next(_prompts.Count)];
        Console.WriteLine($"\n\nList as many responses as you can to the following prompt:\n--- {prompt} ---");
        Console.WriteLine("\nYou begain in:");
        ShowCountdown(5);
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);
        int count = 0;
        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string response = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(response))
            {
                count++;
            }
        }
        Console.WriteLine($"You listed {count} items"); 
        Console.WriteLine(DisplayEndingMessage());
        ShowSpinner(5);
    }
}
