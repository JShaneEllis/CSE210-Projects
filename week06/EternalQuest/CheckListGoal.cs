public class CheckListGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    
    public CheckListGoal(string typeGoal,string name, string descreption, int points, int bonus, int target, int amountCompleted, bool isComplete = false) : base(typeGoal, name, descreption, points, isComplete)
    {
        _typeGoal = typeGoal;
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override void RecordEvent()
    {
        
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetDetailsString()
    {
        return base.GetDetailsString();
    }
    
    public override string GetStringRepresentation()
    {
        string list = $"{_typeGoal}:{_shortName},{_description},{_points},{_bonus},{_target},{_amountCompleted}";
        return list;
    }
    

}