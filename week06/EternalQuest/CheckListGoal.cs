public class CheckListGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    
    public CheckListGoal(string name, string descreption, string points, int target, int bonus) : base(name, descreption, points)
    {
        _target = target;
        _bonus = bonus;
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