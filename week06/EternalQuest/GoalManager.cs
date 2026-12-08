public class GoalManager
{
    public List<Goal> _goals = new List<Goal>();

    private int _score = 0;

    public GoalManager()
    {
         
    }
    public void Start()
    {
        Console.Clear();
        string menu = "";
        while (menu != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine($"Menu Options:");
            Console.WriteLine($"  1. Create New Goal");
            Console.WriteLine($"  2. List Goals");
            Console.WriteLine($"  3. Save Goals");
            Console.WriteLine($"  4. Load Goals");
            Console.WriteLine($"  5. Record Event");
            Console.WriteLine($"  6. Quit");
            Console.Write($"Select a choice from the menu: ");
            menu = Console.ReadLine();  
            if (menu == "1")
            {
                ListGoalNames();
            }
            if (menu == "2")
            {
                Console.WriteLine();
                ListGoalDetails();
            }
            if (menu == "3")
            {
                SaveGoals();
            }
            if (menu == "4")
            {
                LoadGoals();
            }
            if (menu == "5")
            {
                RecordEvent();
            }
            if (menu == "6")
            {
                Console.WriteLine($"\nThank you for setting goals.\n");
            }
        
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\nYou have {_score} points.\n");
    }
    public void ListGoalNames()
    {
        Console.WriteLine($"The types of goals are:");
        Console.WriteLine($"  1. Simple Goal");
        Console.WriteLine($"  2. Eternal Goal");
        Console.WriteLine($"  3. Checklist Goal");
        Console.Write($"Which kind of goal would you like to creat? ");
        CreateGoals();
    
    }    
    public void ListGoalDetails()
    {
        foreach (Goal g in _goals)
        {
            string detail = g.GetDetailsString();
            Console.WriteLine($"{detail}");
        }
    }
    public void CreateGoals()
    {
        string menu = ""; 
        menu = Console.ReadLine();  
        //SimpleGoal
        if (menu == "1")
        { 
        Console.Write($"What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write($"What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write($"What is the amout of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        SimpleGoal simpleGoal = new SimpleGoal("SimpleGoal", name, description, points);
        string listString =  simpleGoal.GetStringRepresentation();
        _goals.Add(simpleGoal);
        Console.WriteLine();
        }

        if (menu == "2")
        // EternalGoal
        {
        Console.Write($"What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write($"What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write($"What is the amout of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        EternalGoal eternalGoal = new EternalGoal("EternalGoal", name, description, points);
        string listString =  eternalGoal.GetStringRepresentation();
        _goals.Add(eternalGoal);
        Console.WriteLine();
        }
        
        if (menu == "3")
        // CheckListGoal
        {
        int amountCompleted = 0;
        Console.Write($"What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write($"What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write($"What is the amout of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        Console.Write($"How many times does this goal need to be accomplished for a bonus? ");
        int target = int.Parse(Console.ReadLine());
        Console.Write($"What is the Bonus for accomplishing it that many times? ");
        int bonus =  int.Parse(Console.ReadLine());
        CheckListGoal checkListGoal = new CheckListGoal("CheckListGoal", name, description, points, bonus, target, amountCompleted);
        string listString =  checkListGoal.GetStringRepresentation();
        _goals.Add(checkListGoal);
        Console.WriteLine();
        }  
    }
    public void RecordEvent()
    {
        int goalNumber = 1;
        Console.WriteLine($"The goals are:");
        foreach (Goal g in _goals)
        {
            string detail = g.GetName();
            Console.WriteLine($"{goalNumber}. {detail}");
            goalNumber++;
        }
            Console.Write($"Which goal did you accomplish? ");
            int index = int.Parse(Console.ReadLine());
            _goals[index - 1].RecordEvent();
            int points = _goals[index-1].GetPoints();
            _score += points;

    }
    public void SaveGoals()
    {
        
    }
    public void LoadGoals()
    {
        
    }

}