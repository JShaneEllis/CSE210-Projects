public class SimpleGoal : Goal
{
    bool _isComplete;
    public SimpleGoal(string name, string descreption, string points) : base(name, descreption, points)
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
        return"";
    }

   

}