public class CheckListGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    
    public CheckListGoal(string typeGoal,string name, string descreption, string points, int bonus, int target, int amountCompleted, bool isComplete = false) : base(typeGoal, name, descreption, points, isComplete)
    {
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
        return "";
    }
    

}