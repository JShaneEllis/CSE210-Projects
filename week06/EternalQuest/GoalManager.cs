public class GoalManager
{
    public List<Goal> _goals = new List<Goal>();

    private int _score;

    public GoalManager()
    {
        
    }
    public void Start()
    {
        string menu = "";
        while (menu != "6")
        {
            Console.Clear();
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
                Console.WriteLine($"\nThank you for setting goals.");
            }
        
        }
    }

    public void DisplayPlayerInfo()
    {
        _score = 0;
        Console.WriteLine($"You have {_score} points.");    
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
        
    }
    public void CreateGoals()
    {
        string menu = ""; 
        menu = Console.ReadLine();  
        if (menu == "1")
        {
        
        Console.Write($"What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write($"What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write($"What is the amout of points associated with this goal? ");
        string points = Console.ReadLine();
        SimpleGoal simpleGoal = new SimpleGoal("SimpleGoal", name, description, points);
        string listString =  simpleGoal.GetStringRepresentation();
        _goals.Add(simpleGoal);

        }
        if (menu == "2")
        {
            CreateGoals();
        }
        if (menu == "3")
        {
             CreateGoals();
        }  
    }
    public void RecordEvent()
    {
        
    }
    public void SaveGoals()
    {
        
    }
    public void LoadGoals()
    {
        
    }

}