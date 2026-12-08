public class EternalGoal : Goal
{
    public EternalGoal(string typeGoal, string name, string descreption, int points) : base(typeGoal, name, descreption, points)
    {
        _typeGoal = typeGoal;        
        _shortName = name;
        _description = descreption;
        _points = points;
    }
    public override void RecordEvent()
    {
        IsComplete();
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override string GetStringRepresentation()
    {
        string list = $"{_typeGoal}:{_shortName},{_description},{_points}";
        return list;
    }

}