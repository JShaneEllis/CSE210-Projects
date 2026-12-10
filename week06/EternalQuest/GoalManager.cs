public class GoalManager
{
    public List<Goal> _goals = new List<Goal>();
    private int _score = 0;
    public GoalManager()
    {
         
    }
    public void Start()
    {
        string load = "";
                Console.Clear();
                Console.Write($"Do you want to load your goals? ( yes or no ) ");
                load = Console.ReadLine();
                if (load == "yes")
                {
                    LoadGoals();
                }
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
                string save = "";
                Console.Write($"Do you want to save your goals? ( yes or no ) ");
                save = Console.ReadLine();
                if (save == "yes")
                {
                    SaveGoals();
                }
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

        // SimpleGoal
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

        // EternalGoal
        if (menu == "2")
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
        
        // CheckListGoal
        if (menu == "3")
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
        if (!_goals[index-1].IsComplete())
        {
            _goals[index - 1].RecordEvent();
            int points = _goals[index-1].GetPoints();
            _score += points;
            Console.WriteLine($"Congraulations! You now have earned {points} points");            
            Console.WriteLine($"You now have {_score} points");
        }
        else
        {
            Console.WriteLine($"Sorry, you have met that goal already.");
        }
    }
    public void SaveGoals()
    {
        Console.Write($"What is the file name for you goal file? ");
        string fileName = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine($"{_score}");
            foreach (Goal g in _goals)
            {
                string line = g.GetStringRepresentation();
                outputFile.WriteLine($"{line}");
            }
        }
    }
    public void LoadGoals()
    {
        Console.Write($"What is the file name for you goal file? ");
        string fileName = Console.ReadLine();
        _goals.Clear(); // Clears the list for new file.
        string[] lines = System.IO.File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            string[] parts = line.Split(",");
            if (int.TryParse(parts[0], out int number))
            {
                _score = number;     
                continue;
            }         
            if (parts[0] == "SimpleGoal")
            {
                int points = int.Parse(parts[3]);   
                bool isComplete = bool.Parse(parts[4]);
                SimpleGoal simpleGoal = new SimpleGoal(parts[0],parts[1], parts[2], points, isComplete);
                string listString =  simpleGoal.GetStringRepresentation();
                _goals.Add(simpleGoal);
            }
            if (parts[0] == "EternalGoal")
            {
                int points = int.Parse(parts[3]);
                EternalGoal eternalGoal = new EternalGoal(parts[0],parts[1], parts[2], points);
                _goals.Add(eternalGoal);
            }
            if (parts[0] == "CheckListGoal")
            {
                int points = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);
                CheckListGoal checkListGoal = new CheckListGoal(parts[0],parts[1], parts[2], points, bonus, target, amountCompleted);
                _goals.Add(checkListGoal);
            }
        }
    }
}