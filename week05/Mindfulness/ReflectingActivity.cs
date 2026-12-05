public class ReflectingActivity : Activity
{
    public ReflectingActivity(string activityName, string description): base(activityName, description)
    {
        Start();
    }
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you overcame a significant challenge.",
        "Recall a moment when you felt truly proud of yourself.",
        "Reflect on a situation where you learned an important lesson.",
        "Consider a time when you helped someone in need.",
        "Think about a moment when you faced your fears and succeeded."
    };
    private List<string> _questions = new List<string>
    {
        "What did you learn from this experience?",
        "How did this experience shape who you are today?",
        "What emotions did you feel during this time?",
        "What would you do differently if faced with a similar situation?",
        "How can you apply the lessons learned to future challenges?"
    };
    public void Start()
    {
        Console.Clear();
        Console.WriteLine(DisplayStartingMessage());
        int duration = GetDuration();
        ShowSpinner(5);
        Random random = new Random();
        string prompt = _prompts[random.Next(_prompts.Count)];
        Console.WriteLine($"\n\nConsider the following prompt:\n--- {prompt} ---");
        Console.WriteLine("\nWhen you have something in mind, press enter to continue.");
        Console.ReadLine();
        Console.WriteLine("\nNow ponder on each of the following questions as they relate to this experience.");
        ShowCountdown(5);
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);
        while (DateTime.Now < endTime)
        {
            string question = _questions[random.Next(_questions.Count)];
            Console.Write($"> {question}");
            ShowSpinner(7);
            Console.WriteLine();
        }
        Console.WriteLine(DisplayEndingMessage());
        ShowSpinner(5);
    }
}
