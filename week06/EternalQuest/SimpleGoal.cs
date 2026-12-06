public class SimpleGoal : Goal
{
    bool _isComplete;
    public SimpleGoal(string typeGoal, string name, string descreption, string points, bool isComplet = false) : base(typeGoal, name, descreption, points, isComplet)
    {
        _shortName = name;
        _description = descreption;
        _points = points;
        _typeGoal = typeGoal;
        _isComplete = isComplet;
        GetStringRepresentation();
    }
    public override void RecordEvent()
    {
        
    }
    public override bool IsComplete()
    {
        _isComplete = false;
        return false;
    }
    public override string GetStringRepresentation()
    {
        string list = $"{_typeGoal}:{_shortName},{_description},{_points},{_isComplete}";
        return list;
    }

   

}