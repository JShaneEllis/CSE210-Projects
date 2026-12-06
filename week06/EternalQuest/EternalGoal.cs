public class EternalGoals : Goal
{
    public EternalGoals(string typeGoal, string name, string descreption, string points, bool isComplete = false) : base(typeGoal, name, descreption, points, isComplete)
    {
        
    }
    public override void RecordEvent()
    {
        
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetStringRepresentation()
    {
        return "";
    }

}